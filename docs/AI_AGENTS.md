# توثيق نظام الذكاء الاصطناعي في مشروع TagerAI (AI Agents Reference Manual)

هذا المستند هو المرجع المعماري الشامل والتقيل لنظام الذكاء الاصطناعي (AI System) في مشروع **TagerAI**. تم تصميمه ليكون المصدر الأساسي لأي مهندس أو عميل ذكاء اصطناعي (AI Agent) آخر يرغب في فهم، صيانة، أو تصحيح المشاكل المتعلقة بالـ Agents وسير العمل (Workflow).

---

## 1. الهيكل العام لنظام الذكاء الاصطناعي (High-Level Architecture)

يعتمد نظام الذكاء الاصطناعي في TagerAI على تصميم **Clean Architecture** ويرتكز على مكتبة `Microsoft.Extensions.AI`. الفكرة الأساسية هي دمج الـ LLM مع منطق الأعمال في قاعدة البيانات بشكل مرن وآمن عبر طبقة توجيه لا تعتمد بالكامل على قرارات النموذج العشوائية وإنما تدمج الشروط المحددة (Deterministic Code) مع الذكاء الاصطناعي.

### المكونات الرئيسية:
1. **الوسيط المركزي (AiMessageOrchestrator)**:Hub معالجة الرسائل الواردة وتوجيهها للعملاء المناسبين والتحكم بمسار الشراء.
2. **عملاء الذكاء الاصطناعي (Core AI Agents)**:
   - **OrchestratorAgent (محدد النية)**
   - **OrderAgent (مستخرج سلة المشتريات والطلبات)**
   - **CustomerReplyAgent (مجيب الاستفسارات العام)**
3. **أداة البحث الصارمة (SearchActiveProductsTool)**
4. **خدمة الحفظ والاستمرار (OrderDraftPersistenceService)**
5. **خدمة جدار الحماية والتحقق (GuardrailService)**

```mermaid
graph TD
    A["رسالة العميل (Customer Message)"] --> B["الوسيط (AiMessageOrchestrator)"]
    B --> C{"هل توجد سلة نشطة؟"}
    C -->|نعم: Sticky Routing| D{"هل الرسالة تحوي أمر حتمي؟ <br> (عرض، إلغاء، تأكيد، مسح)"}
    D -->|نعم| E["مسار محدد (Deterministic Bypass)<br>لا استدعاء للـ LLM"]
    D -->|لا| F["OrderAgent (LLM)"]
    C -->|لا| G["OrchestratorAgent (تصنيف النية)"]
    G -->|Purchase| F
    G -->|Inquiry / Others| H["CustomerReplyAgent (LLM)"]
    F --> I["Guardrail Check"]
    I -->|تمرير| J["OrderDraftPersistenceService (دمج وحفظ)"]
    I -->|حظر| K["رفض / طلب تعديل"]
```

---

## 2. الوسيط المركزي: `AiMessageOrchestrator`

الملف المسؤول: [`AiMessageOrchestrator.cs`](file:///d:/GP/BackEnd/TagerAI.BLL/Orchestrators/AiMessageOrchestrator.cs)

هو المدير التنفيذي للمحادثة. يقوم بالخطوات التالية عند استقبال أي رسالة:
1. **تحميل حالة السلة النشطة**: يتحقق من وجود `OrderDraft` غير فارغ للعميل الحالي.
2. **التوجيه اللزج (Sticky Routing)**:
   إذا كانت هناك سلة مشتريات نشطة بها عناصر، يتم توجيه كل الرسائل تلقائياً إلى مسار الشراء (`OrderAgent`) لتجنب خروج العميل عن مسار الطلب بالخطأ، إلا إذا كانت الرسالة تحتوي على أمر إلغاء صريح.
3. **المسارات الحتمية (Deterministic Bypass)**:
   لتجنب العشوائية وتوفير التكاليف، يتم رصد الكلمات الأساسية لبعض العمليات الحيوية وتطبيقها برمجياً دون استثارة الـ LLM أو تشغيل خدمة Guardrail:
   - **عرض السلة (Show Cart)**: يتم إطلاقها بكلمات مثل "عرض السلة"، "سلتي"، "my cart"، "show cart". تسحب البيانات مباشرة من قاعدة البيانات وتنسقها عبر كود C# (`FormatCartReply`).
   - **إلغاء الطلب (Cancel Order)**: تمسح السلة وتنهي مسار الشراء اللزج مع إرسال رسالة إلغاء.
   - **مسح السلة (Clear Cart)**: تفرغ السلة وتبقي العميل داخل الـ Purchase Workflow لإضافة عناصر جديدة.
   - **تأكيد الطلب (Confirm Order)**: يتم التحقق أولاً من اكتمال المعرفات (`IsDraftAllIdsResolved`) أو ضبط العلم من الـ AI (`isOrderComplete`). ثم يتم استدعاء `ConfirmDraftAsync` برمجياً من خلال السلة المخزنة في قاعدة البيانات مباشرة **ولا يتم إعادة بناء السلة عبر الـ LLM أبداً**.

---

## 3. تفاصيل عملاء الذكاء الاصطناعي (Core Agents Details)

### 3.1. محدد النية النية (`OrchestratorAgent`)
*   **الملف المسؤول**: [`OrchestratorAgent.cs`](file:///d:/GP/BackEnd/TagerAI.AI/Agents/OrchestratorAgent.cs)
*   **الملف الموجه (Prompt)**: [`orchestrator.prompt.txt`](file:///d:/GP/BackEnd/TagerAI.AI/Prompts/Resources/orchestrator.prompt.txt)
*   **الوظيفة**: تصنيف رسالة المستخدم الأولى إلى واحدة من النوايا التالية:
    - `Purchase`: عند الرغبة في الشراء أو التعديل على الطلب (يدعم مرادفات بالإنجليزية والعربية مثل "عايز تيشيرت", "add a black hoodie", "buy").
    - `Inquiry`: استفسار عام عن الأسعار، الفروع، أو مواعيد العمل.
    - `Complaint`: شكاوى.
    - `Followup`: متابعة شحنة/طلب سابق.
    - `Unclear`: غير واضح.
*   **نوع المخرجات**: JSON يطابق الموديل `IntentClassificationResult`.

### 3.2. وكيل المشتريات والطلبات (`OrderAgent`)
*   **الملف المسؤول**: [`OrderAgent.cs`](file:///d:/GP/BackEnd/TagerAI.AI/Agents/OrderAgent.cs)
*   **الملف الموجه (Prompt)**: [`order-agent.prompt.txt`](file:///d:/GP/BackEnd/TagerAI.AI/Prompts/Resources/order-agent.prompt.txt)
*   **الوظيفة**: استخراج عناصر الطلبات والتفاصيل (اسم المنتج، اللون، الحجم، الكمية) ومطابقتها ببيانات الكتالوج الفعلي باستخدام أداة البحث.
*   **سلوك التخزين (Cart Modification & ID Preservation)**:
    - يزود النظام الـ `OrderAgent` بالحالة الحالية للسلة عبر جزء `CURRENT SHOPPING CART STATE` في الـ System Prompt.
    - يُطلب من الـ LLM الحفاظ على المعرفات مثل `productId`, `productVariantId`, و `sizeStockId` للعناصر غير المتأثرة بالتعديل، لتفادي مشكلة مسح الـ GUIDs أو تركها فارغة (`Guid.Empty`).
    - يجب أن يُخرج النموذج القائمة الكاملة النهائية المرغوبة للمشتريات تحت مصفوفة `items` في الـ JSON.
*   **نوع المخرجات**: JSON يطابق الموديل `OrderExtractionResult`.

### 3.3. وكيل الرد على العملاء واستفسارات الكتالوج (`CustomerReplyAgent`)
*   **الملف المسؤول**: [`CustomerReplyAgent.cs`](file:///d:/GP/BackEnd/TagerAI.AI/Agents/CustomerReplyAgent.cs)
*   **الملف الموجه (Prompt)**: [`customer-reply-agent.prompt.txt`](file:///d:/GP/BackEnd/TagerAI.AI/Prompts/Resources/customer-reply-agent.prompt.txt)
*   **الوظيفة**: الإجابة على الأسئلة العامة أو البحث في الكتالوج لعرض أسعار المنتجات المتاحة ومواصفاتها.
*   **الأدوات**: يستخدم أداة `search_active_products` للبحث عن المنتجات بالاسم أو اللون أو المقاس ثم صياغة رد طبيعي.
*   **نوع المخرجات**: JSON يطابق الموديل `CustomerReplyResult`.

---

## 4. الأدوات والخدمات المساعدة (Tools & Helper Services)

### 4.1. أداة البحث: `SearchActiveProductsTool`
*   **الملف المسؤول**: [`SearchActiveProductsTool.cs`](file:///d:/GP/BackEnd/TagerAI.AI/Tools/SearchActiveProductsTool.cs)
*   **الوظيفة**: توفر وسيلة لربط الـ Agents بقاعدة بيانات المنتجات النشطة بالاعتماد على محرك ناقلات المنتجات (Vector Search) أو البحث النصي.
*   **المدخلات**: `query` (نص البحث), `size` (اختياري), `color` (اختياري).
*   **القاعدة المعمارية الجوهرية**: تترجم الألوان والكلمات العربية إلى الإنجليزية قبل البحث (مثل "أبيض" -> "White") لضمان الحصول على نتائج مطابقة، نظراً لأن الكتالوج مخزن بالإنجليزية.

### 4.2. خدمة جدار الحماية والتحقق: `GuardrailService`
*   **الملف المسؤول**: [`GuardrailService.cs`](file:///d:/GP/BackEnd/TagerAI.AI/Guardrails/GuardrailService.cs)
*   **الوظيفة**: فحص المخرجات المنبثقة عن الـ Agents والتأكد من توافقها مع القواعد الصارمة قبل استمرار الطلب أو الرد.
*   **قواعد فحص الطلبات (`CheckOrderDraftAsync`)**:
    - تمنع تمرير السلة إذا كانت تحتوي على قيمة `Guid.Empty` لأحد المعرفات الحيوية.
    - تمنع تمرير السلات ذات الثقة المنخفضة جداً (Confidence < Threshold) في العناصر الأساسية كالحجم واللون وتطلب الاستيضاح من العميل أولاً.

### 4.3. خدمة الاستمرارية والدمج الذكي: `OrderDraftPersistenceService`
*   **الملف المسؤول**: [`OrderDraftPersistenceService.cs`](file:///d:/GP/BackEnd/TagerAI.AI/Services/OrderDraftPersistenceService.cs)
*   **الوظيفة**: مسؤولة عن كتابة ومزامنة الطلب المستخرج إلى قاعدة البيانات وعمل دمج ذكي (`MergeDraftItems`) بين السلة القديمة والتعديلات الجديدة.
*   **خوارزمية الدمج والتصحيح الذاتي (GUID Healing)**:
    - يستقبل التابع عناصر السلة الجديدة المنتجة بواسطة الـ LLM وعناصر السلة المسجلة سابقاً في قاعدة البيانات.
    - يقوم بإلغاء أي عنصر كميته صفر أو سالبة (إشارة الحذف من الـ LLM).
    - يصحح المعرفات المفقودة (GUID Healing): إذا فقد الـ LLM المعرف لمنتج موجود مسبقاً طابق اسمه ولونه ومقاسه، تقوم الخدمة باسترداد الـ IDs القديمة تلقائياً من السلة السابقة وتنسخها لتفادي مشاكل الفقد المفاجئ للمعرفات.
    - يتحقق من عدم وجود `Guid.Empty` ويحولها إلى `null`.
    - يدمج الوحدات المتطابقة (نفس الـ VariantId والـ SizeStockId) بجمع كمياتها لمنع تكرار الصفوف في نفس الكارت.
    - يعتمد على خيارات فك التسييل (JsonSerializerOptions) باستخدام `JsonSerializerDefaults.Web` لمطابقة سمات camelCase الخاصة بالـ JSON.

---

## 5. قواعد هامة لحل المشاكل وتجنب الأعطال (Troubleshooting & Invariants)

إذا واجهت أي مشكلة سلوكية في المستقبل، تحقق من النقاط التالية لمعرفة وتصحيح السبب:

1. **اختفاء المنتجات أو المعرفات أثناء تعديل السلة**:
   - تأكد من أن الـ `OrderDraftPersistenceService.MergeDraftItems` تعمل بشكل سليم ولا تفوت مطابقة الميزات.
   - تحقق من أن الـ System Prompt لـ `order-agent` يحتوي على `CURRENT SHOPPING CART STATE` وأن الـ LLM يعاد تزويده بالبيانات الصحيحة عبر `TagerAiSessionContextProvider`.

2. **فشل تأكيد الطلب باستمرار**:
   - تأكد من أن جميع المنتجات في السلة تمتلك `productId` و `productVariantId` و `sizeStockId` حقيقية وتخالف `Guid.Empty` أو `null`.
   - المشغل يمنع تأكيد الطلب إلا إذا تحقق كود `IsDraftAllIdsResolved()` للتأكد من تخطي النواقص.

3. **تصنيف رسائل الشراء البسيطة كاستفسار (Inquiry)**:
   - راجع قسم الأمثلة في `orchestrator.prompt.txt` وتأكد من تغطية لغة العميل (عربي، إنجليزي، فرانكو).

4. **تكرار ظهور تنبيه "ConversationNotfound"**:
   - يحدث عندما يكون التنسيق الجاري للـ SessionContext عبر `TagerAiSessionContextProvider` غير معبّر عن قيمة `conversationId` أو `tenantId` الحقيقية أثناء معالجة رسائل الـ HTTP في الخلفية.

5. **فقدان حالة المزامنة بين السلة المعروضة برمجياً وقاعدة البيانات**:
   - السلة المطبوعة للعميل خلال "عرض السلة" تعتمد كلياً على منطق `FormatCartReply` المباشر برمجياً دون تدخل الـ LLM. أي خلل في بيانات السلة يعود لخطأ في تخزين الـ JSON المسيل في حقل `OrderDraft.Items`.

---
