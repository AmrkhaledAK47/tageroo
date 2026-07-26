namespace TagerAI.AI.Guardrails;

public enum GuardrailOutcome
{
    Pass,
    Flag,
    Block
}

public class GuardrailResult<T>
{
    public GuardrailOutcome Outcome { get; set; }
    public string Reason { get; set; } = string.Empty;
    public T Data { get; set; } = default!;
}
