using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Pgvector;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    normalized_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    concurrency_stamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    last_login_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    user_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    normalized_user_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    normalized_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    email_confirmed = table.Column<bool>(type: "boolean", nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: true),
                    security_stamp = table.Column<string>(type: "text", nullable: true),
                    concurrency_stamp = table.Column<string>(type: "text", nullable: true),
                    phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    phone_number_confirmed = table.Column<bool>(type: "boolean", nullable: false),
                    two_factor_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    lockout_end = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    lockout_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    access_failed_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "role_claims",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_type = table.Column<string>(type: "text", nullable: true),
                    claim_value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_role_claims_asp_net_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tenants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    store_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "active"),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenants", x => x.id);
                    table.ForeignKey(
                        name: "fk_tenants_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_tenants_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "user_claims",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_type = table.Column<string>(type: "text", nullable: true),
                    claim_value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_claims_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_logins",
                columns: table => new
                {
                    login_provider = table.Column<string>(type: "text", nullable: false),
                    provider_key = table.Column<string>(type: "text", nullable: false),
                    provider_display_name = table.Column<string>(type: "text", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_logins", x => new { x.login_provider, x.provider_key });
                    table.ForeignKey(
                        name: "fk_user_logins_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "fk_user_roles_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_tokens",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    login_provider = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_tokens", x => new { x.user_id, x.login_provider, x.name });
                    table.ForeignKey(
                        name: "fk_user_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "activity_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    entity_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_logs", x => x.id);
                    table.ForeignKey(
                        name: "fk_activity_logs_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_activity_logs_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_categories", x => x.id);
                    table.ForeignKey(
                        name: "fk_categories_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "channel_oauth_states",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    state_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    consumed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_channel_oauth_states", x => x.id);
                    table.ForeignKey(
                        name: "fk_channel_oauth_states_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_channel_oauth_states_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "channels",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    external_account_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    display_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    access_token = table.Column<string>(type: "text", nullable: false),
                    refresh_token = table.Column<string>(type: "text", nullable: true),
                    token_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "connected"),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_channels", x => x.id);
                    table.ForeignKey(
                        name: "fk_channels_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_channels_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_channels_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "conversation_tags",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conversation_tags", x => x.id);
                    table.ForeignKey(
                        name: "fk_conversation_tags_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_conversation_tags_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_conversation_tags_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "customer_tags",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_tags", x => x.id);
                    table.ForeignKey(
                        name: "fk_customer_tags_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_customer_tags_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_customer_tags_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    address = table.Column<string>(type: "text", nullable: true),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    total_orders = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    last_active_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customers", x => x.id);
                    table.ForeignKey(
                        name: "fk_customers_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invitations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    invited_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    accepted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_invitations", x => x.id);
                    table.ForeignKey(
                        name: "fk_invitations_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_invitations_users_accepted_by_user_id",
                        column: x => x.accepted_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_invitations_users_invited_by_user_id",
                        column: x => x.invited_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    message = table.Column<string>(type: "text", nullable: false),
                    entity_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_read = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    notification_day = table.Column<DateOnly>(type: "date", nullable: false, computedColumnSql: "((created_at AT TIME ZONE 'UTC')::date)", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notifications", x => x.id);
                    table.ForeignKey(
                        name: "fk_notifications_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_notifications_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tenant_features",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    feature_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_features", x => x.id);
                    table.ForeignKey(
                        name: "fk_tenant_features_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tenant_memberships",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "active"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_memberships", x => x.id);
                    table.ForeignKey(
                        name: "fk_tenant_memberships_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_tenant_memberships_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_tenant_memberships_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_tenant_memberships_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "webhook_deliveries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    body_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    resolved_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "pending"),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    next_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    lease_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lease_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_error = table.Column<string>(type: "text", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_webhook_deliveries", x => x.id);
                    table.ForeignKey(
                        name: "fk_webhook_deliveries_tenants_resolved_tenant_id",
                        column: x => x.resolved_tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    base_price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "active"),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                    table.ForeignKey(
                        name: "fk_products_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_products_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_products_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_products_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "conversations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    instagram_thread_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    customer_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    customer_channel_handle = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    unread_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    last_message_preview = table.Column<string>(type: "text", nullable: true),
                    last_message_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "open"),
                    assigned_to = table.Column<Guid>(type: "uuid", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conversations", x => x.id);
                    table.ForeignKey(
                        name: "fk_conversations_channels_channel_id",
                        column: x => x.channel_id,
                        principalTable: "channels",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_conversations_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_conversations_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_conversations_users_assigned_to",
                        column: x => x.assigned_to,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "customer_channels",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    external_channel_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    username = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_channels", x => x.id);
                    table.ForeignKey(
                        name: "fk_customer_channels_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_customer_channels_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "customer_tag_relations",
                columns: table => new
                {
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tag_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "manual"),
                    ai_confidence = table.Column<decimal>(type: "numeric(4,3)", nullable: true),
                    applied_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_tag_relations", x => new { x.customer_id, x.tag_id });
                    table.ForeignKey(
                        name: "fk_customer_tag_relations_customer_tags_tag_id",
                        column: x => x.tag_id,
                        principalTable: "customer_tags",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_customer_tag_relations_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_customer_tag_relations_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_variants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sku = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    color = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "active"),
                    low_stock_threshold = table.Column<int>(type: "integer", nullable: false, defaultValue: 5),
                    images = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb"),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_variants", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_variants_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_product_variants_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_product_variants_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_product_variants_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "channel_action_deliveries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    action_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    recipient_external_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "pending"),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    next_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    lease_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lease_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_error = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_channel_action_deliveries", x => x.id);
                    table.ForeignKey(
                        name: "fk_channel_action_deliveries_channels_channel_id",
                        column: x => x.channel_id,
                        principalTable: "channels",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_channel_action_deliveries_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_channel_action_deliveries_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "conversation_tag_relations",
                columns: table => new
                {
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tag_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "manual"),
                    ai_confidence = table.Column<decimal>(type: "numeric(4,3)", nullable: true),
                    applied_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conversation_tag_relations", x => new { x.conversation_id, x.tag_id });
                    table.ForeignKey(
                        name: "fk_conversation_tag_relations_conversation_tags_tag_id",
                        column: x => x.tag_id,
                        principalTable: "conversation_tags",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_conversation_tag_relations_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_conversation_tag_relations_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sender_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    sender_id = table.Column<Guid>(type: "uuid", nullable: true),
                    channel_message_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    client_message_id = table.Column<Guid>(type: "uuid", nullable: true),
                    content = table.Column<string>(type: "text", nullable: false),
                    content_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "text"),
                    ai_generated = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    delivery_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "pending"),
                    last_error = table.Column<string>(type: "text", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_messages", x => x.id);
                    table.ForeignKey(
                        name: "fk_messages_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_messages_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_messages_users_sender_id",
                        column: x => x.sender_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "order_drafts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    items = table.Column<string>(type: "jsonb", nullable: false),
                    source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "manual"),
                    ai_meta = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_drafts", x => x.id);
                    table.ForeignKey(
                        name: "fk_order_drafts_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_order_drafts_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_order_drafts_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_order_drafts_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_order_drafts_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    order_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    current_state = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "received"),
                    total_amount = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    shipping_address = table.Column<string>(type: "text", nullable: true),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    special_instructions = table.Column<string>(type: "text", nullable: true),
                    source_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "manual"),
                    confirmed_by_ai = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    assigned_to = table.Column<Guid>(type: "uuid", nullable: true),
                    confirmation_sent = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    confirmation_sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    exported_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    undo_deadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    auto_send_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_orders", x => x.id);
                    table.ForeignKey(
                        name: "fk_orders_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_orders_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_orders_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_orders_users_assigned_to",
                        column: x => x.assigned_to,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_orders_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_orders_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "product_embeddings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_variant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    embedding = table.Column<Vector>(type: "vector(1536)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_embeddings", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_embeddings_product_variants_product_variant_id",
                        column: x => x.product_variant_id,
                        principalTable: "product_variants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_product_embeddings_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_variant_size_stocks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_variant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    size_label = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    stock_quantity = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_variant_size_stocks", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_variant_size_stocks_product_variants_product_varian",
                        column: x => x.product_variant_id,
                        principalTable: "product_variants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_product_variant_size_stocks_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "attachments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    url = table.Column<string>(type: "text", nullable: false),
                    mime_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    file_size = table.Column<int>(type: "integer", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attachments", x => x.id);
                    table.ForeignKey(
                        name: "fk_attachments_messages_message_id",
                        column: x => x.message_id,
                        principalTable: "messages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_attachments_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "message_dispatches",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    provider_message_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "pending"),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    last_error = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_dispatches", x => x.id);
                    table.ForeignKey(
                        name: "fk_message_dispatches_messages_message_id",
                        column: x => x.message_id,
                        principalTable: "messages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "message_product_attachments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    currency_code = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    image_url = table.Column<string>(type: "text", nullable: false),
                    product_url = table.Column<string>(type: "text", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_product_attachments", x => x.id);
                    table.ForeignKey(
                        name: "fk_message_product_attachments_messages_message_id",
                        column: x => x.message_id,
                        principalTable: "messages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_message_product_attachments_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "order_status_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    to_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    changed_by = table.Column<Guid>(type: "uuid", nullable: true),
                    changed_by_ai = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    note = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_status_history", x => x.id);
                    table.ForeignKey(
                        name: "fk_order_status_history_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_order_status_history_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_order_status_history_users_changed_by",
                        column: x => x.changed_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "order_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_variant_size_stock_id = table.Column<Guid>(type: "uuid", nullable: true),
                    product_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    variant_label = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    size_label = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    unit_price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_order_items_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_order_items_product_variant_size_stocks_product_variant_siz",
                        column: x => x.product_variant_size_stock_id,
                        principalTable: "product_variant_size_stocks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_order_items_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "concurrency_stamp", "name", "normalized_name" },
                values: new object[,]
                {
                    { new Guid("40aae1ab-fb98-b3e9-c915-7916ab288ecb"), "7d88ed45-6b95-eb4d-43ef-5e1d533fd488", "agent", "AGENT" },
                    { new Guid("8abbd6b7-42b0-0e58-c9e4-f7c6b6ac2ab1"), "1f52b281-5131-1d2a-266e-2e20edc41d45", "Admin", "ADMIN" },
                    { new Guid("ae5c6746-0002-d028-4ede-2aa0e920281c"), "972b0880-1cb2-4872-5cb0-18cc1e442c3c", "Merchant", "MERCHANT" },
                    { new Guid("c7f49d0c-4810-f1ae-f31a-e48bf8e831f6"), "17690929-2d03-e556-9d0c-a26ae5fd3d79", "owner", "OWNER" },
                    { new Guid("ef4c7cdf-0b85-c2f6-fb3e-8bb40e81228d"), "3f6fdab8-780d-46bc-89ab-f8500129a9a7", "viewer", "VIEWER" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "access_failed_count", "concurrency_stamp", "created_at", "deleted_at", "email", "email_confirmed", "last_login_at", "lockout_enabled", "lockout_end", "name", "normalized_email", "normalized_user_name", "password_hash", "phone", "phone_number_confirmed", "security_stamp", "two_factor_enabled", "updated_at", "user_name" },
                values: new object[,]
                {
                    { new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), 0, "ef8de48f-db6c-649d-6949-8c9b6461c4f5", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "yara@hanoutelbanat.local", true, new DateTimeOffset(new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, null, "Yara Mahmoud", "YARA@HANOUTELBANAT.LOCAL", "YARA@HANOUTELBANAT.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", "+20 101 333 4455", true, "8af0babe56fccb3b722a8da1ee3b37a6", false, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "yara@hanoutelbanat.local" },
                    { new Guid("30fc5bba-1338-bf58-96ae-115ee149dbb6"), 0, "bf2325f5-458a-69b5-2fa5-c2d83dc30d14", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "karim@cairostreet.local", true, new DateTimeOffset(new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, null, "Karim Adel", "KARIM@CAIROSTREET.LOCAL", "KARIM@CAIROSTREET.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", "+20 120 444 5566", true, "112be2019f59125dc3fb020f5dfe3387", false, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "karim@cairostreet.local" },
                    { new Guid("510b6ed1-63bc-304d-fa65-0a08b47328db"), 0, "3065fb52-90a3-e7b6-1552-6f7351825f65", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "omar.viewer@agency.local", true, new DateTimeOffset(new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, null, "Omar Analytics", "OMAR.VIEWER@AGENCY.LOCAL", "OMAR.VIEWER@AGENCY.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", "+20 102 222 3344", true, "df35c7d9d20cc234ccbf1a6726c7045b", false, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "omar.viewer@agency.local" },
                    { new Guid("7a5b3951-0102-bc72-63fa-634b76b8c709"), 0, "d74aa4b2-a1c6-a524-eebc-399bedfff3e0", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "laila@alexaccessories.local", true, new DateTimeOffset(new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, null, "Laila Nabil", "LAILA@ALEXACCESSORIES.LOCAL", "LAILA@ALEXACCESSORIES.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", "+20 122 888 9900", true, "4ea6ad4721251713a641118d6030d121", false, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "laila@alexaccessories.local" },
                    { new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), 0, "ad1fc80f-7f6c-1602-6455-7da275ab2a16", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "salma@hanoutelbanat.local", true, new DateTimeOffset(new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, null, "Salma Hassan", "SALMA@HANOUTELBANAT.LOCAL", "SALMA@HANOUTELBANAT.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", "+20 100 111 2233", true, "88e79899c8e46b0951b35a2311bafe6d", true, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "salma@hanoutelbanat.local" },
                    { new Guid("834109dc-82b3-8b28-dffd-c5769aae6fbc"), 0, "4c3142d4-4c24-4a7b-006c-3309329e59d3", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "removed.agent@hanoutelbanat.local", true, null, true, null, "Removed Agent", "REMOVED.AGENT@HANOUTELBANAT.LOCAL", "REMOVED.AGENT@HANOUTELBANAT.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", "+20 155 000 1111", true, "d6cc435cff2d63c17e835312d7ef68f5", false, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "removed.agent@hanoutelbanat.local" },
                    { new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), 0, "ccdef448-9070-d3e5-609a-4a691c64d5dd", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "nadine@cairostreet.local", true, new DateTimeOffset(new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, null, "Nadine Samy", "NADINE@CAIROSTREET.LOCAL", "NADINE@CAIROSTREET.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", "+20 111 777 8899", true, "452036cf559369f800637d78cfd16eb8", false, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "nadine@cairostreet.local" },
                    { new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), 0, "fd31557b-bc58-9874-493f-759382bd68ac", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "platform.admin@tagerai.local", true, new DateTimeOffset(new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, null, "TagerAI Platform Admin", "PLATFORM.ADMIN@TAGERAI.LOCAL", "PLATFORM.ADMIN@TAGERAI.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", "+20 100 000 0001", true, "c5e4559bf601fe78eb8f5677ea9d80c8", true, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "platform.admin@tagerai.local" },
                    { new Guid("f7b2df34-41ec-71ec-87d2-996961eba1f1"), 0, "39451f3f-2dc8-d0a4-9c4c-2930c8fc480e", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "mariam.invited@hanoutelbanat.local", true, new DateTimeOffset(new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, null, "Mariam Tarek", "MARIAM.INVITED@HANOUTELBANAT.LOCAL", "MARIAM.INVITED@HANOUTELBANAT.LOCAL", "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v/R3wpSynGYFRgzSEaDwK/F+oVyPyIu61VE3doHVRDPpw==", null, false, "6a29571ee1ec439dea1907954e773ec2", false, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "mariam.invited@hanoutelbanat.local" }
                });

            migrationBuilder.InsertData(
                table: "refresh_tokens",
                columns: new[] { "id", "created_at", "created_by", "expires_at", "revoked_at", "token", "updated_at", "updated_by", "user_id" },
                values: new object[,]
                {
                    { new Guid("6511894f-06fd-7cf1-1906-4c33a6e0e6e8"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new DateTimeOffset(new DateTime(2026, 7, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "demo-refresh-token-a-owner", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6") },
                    { new Guid("e7fc2ea8-0fb6-59c5-5e17-bfc28478e4f1"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new DateTimeOffset(new DateTime(2026, 7, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "demo-refresh-token-b-owner", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("30fc5bba-1338-bf58-96ae-115ee149dbb6") }
                });

            migrationBuilder.InsertData(
                table: "tenants",
                columns: new[] { "id", "created_at", "created_by", "deleted_at", "slug", "status", "store_name", "updated_at", "updated_by" },
                values: new object[,]
                {
                    { new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "demo-alex-accessories", "suspended", "Alex Accessories", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("36e376ba-06b0-adb4-2f55-4dd3b9f3fa8e"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "demo-cancelled-store", "cancelled", "Cancelled Demo Store", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "demo-cairo-street-lab", "active", "Cairo Street Lab", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "demo-hanout-el-banat", "active", "Hanout El Banat", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") }
                });

            migrationBuilder.InsertData(
                table: "user_roles",
                columns: new[] { "role_id", "user_id" },
                values: new object[,]
                {
                    { new Guid("ae5c6746-0002-d028-4ede-2aa0e920281c"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167") },
                    { new Guid("ae5c6746-0002-d028-4ede-2aa0e920281c"), new Guid("30fc5bba-1338-bf58-96ae-115ee149dbb6") },
                    { new Guid("ae5c6746-0002-d028-4ede-2aa0e920281c"), new Guid("510b6ed1-63bc-304d-fa65-0a08b47328db") },
                    { new Guid("ae5c6746-0002-d028-4ede-2aa0e920281c"), new Guid("7a5b3951-0102-bc72-63fa-634b76b8c709") },
                    { new Guid("ae5c6746-0002-d028-4ede-2aa0e920281c"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6") },
                    { new Guid("ae5c6746-0002-d028-4ede-2aa0e920281c"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7") },
                    { new Guid("8abbd6b7-42b0-0e58-c9e4-f7c6b6ac2ab1"), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("ae5c6746-0002-d028-4ede-2aa0e920281c"), new Guid("f7b2df34-41ec-71ec-87d2-996961eba1f1") }
                });

            migrationBuilder.InsertData(
                table: "activity_logs",
                columns: new[] { "id", "action", "created_at", "entity_id", "entity_type", "metadata", "tenant_id", "user_id" },
                values: new object[,]
                {
                    { new Guid("4c1a5b24-9fa7-0aed-9269-b3df77d4d961"), "seed.created", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "tenant", "{\"source\":\"static_seed\"}", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new Guid("30fc5bba-1338-bf58-96ae-115ee149dbb6") },
                    { new Guid("82310f73-11e3-f5be-cb01-83df5def2dc0"), "order.status_changed", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), "order", "{\"to\":\"shipped\"}", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167") },
                    { new Guid("aa04087d-67d7-4b01-4300-9db7b561fae1"), "seed.created", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "tenant", "{\"source\":\"static_seed\"}", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6") }
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "id", "created_at", "name", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("36e35d6f-ae6b-e717-1dbc-2ed56c1507b2"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "T-Shirts", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("381b4ea9-e5ee-dc82-4ef9-06177165f57f"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Accessories", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("40272b98-85a2-2ab4-03ad-4179661ef176"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Abayas", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("5968c750-2df7-dcee-1c35-4a0c0b527b5d"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hoodies", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("726e2c86-0a00-75ae-4753-4268b86ae75c"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Caps", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("9200266a-db97-28b5-efe2-5bba591a1913"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Dresses", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "channels",
                columns: new[] { "id", "access_token", "created_at", "created_by", "deleted_at", "display_name", "external_account_id", "refresh_token", "status", "tenant_id", "token_expires_at", "type", "updated_at", "updated_by" },
                values: new object[,]
                {
                    { new Guid("5f77eac1-7e79-f347-b277-78eec6895880"), "fake_enc_access_token_a-channel", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "hanout_el_banat", "ig_hanout_el_banat", "fake_enc_refresh_token_a-channel", "connected", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 8, 26, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "instagram", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("658fe083-c2ae-db0f-073d-feea1ba6ec5f"), "fake_enc_access_token_a-error-channel", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "hanout_backup_error", "ig_hanout_backup_error", "fake_enc_refresh_token_a-error-channel", "error", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), null, "instagram", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("7396828c-4ff5-8a6c-b34d-0c1fb0c361ab"), "fake_enc_access_token_b-channel", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "cairo_street_lab", "ig_cairo_street_lab", "fake_enc_refresh_token_b-channel", "expired", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "instagram", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("86b83e29-dafe-7c8e-685b-86e2b86786ab"), "fake_enc_access_token_c-channel", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "alex_accessories", "ig_alex_accessories", "fake_enc_refresh_token_c-channel", "disconnected", new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), null, "instagram", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") }
                });

            migrationBuilder.InsertData(
                table: "conversation_tags",
                columns: new[] { "id", "color", "created_at", "created_by", "deleted_at", "name", "tenant_id", "updated_at", "updated_by" },
                values: new object[,]
                {
                    { new Guid("00d4167b-63c4-73ae-eee7-21fa903c8cbe"), "#2563EB", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Follow Up", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("104712c3-031b-1213-6da8-09f1f69d01be"), "#2563EB", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Follow Up", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("29110362-281a-0fa7-fd3f-2a1e8e34d793"), "#9333EA", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Payment Pending", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("3c165f81-ab59-1648-6da7-2bd38ab1b911"), "#DC2626", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Urgent", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("e69d9294-1c89-58c9-1edc-9c5aee908131"), "#9333EA", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Payment Pending", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("f9aa1f73-5377-c6db-3905-539d007fbea6"), "#DC2626", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Urgent", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") }
                });

            migrationBuilder.InsertData(
                table: "customer_tags",
                columns: new[] { "id", "color", "created_at", "created_by", "deleted_at", "name", "tenant_id", "updated_at", "updated_by" },
                values: new object[,]
                {
                    { new Guid("00c63254-a164-005d-02dd-47e8055bf6fe"), "#F59E0B", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Price Sensitive", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("6300053b-1a30-1c53-940b-de79b6c8ac23"), "#22C55E", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Repeat Customer", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("77774f0e-5902-49fd-38cb-5e0a23d61518"), "#E11D48", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "VIP", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("9c78e197-7db6-e47b-7447-5b88831434c6"), "#10B981", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Repeat Customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("ab12e2cc-9551-5273-7e28-2af90e4357aa"), "#6366F1", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "VIP", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("ab754bbd-bcdd-46cc-8085-b48776e9ebbe"), "#6B7280", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Old Segment", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("e0d682f2-4c3b-cd4f-54bc-6927c8c71747"), "#F97316", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Price Sensitive", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") }
                });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "address", "city", "created_at", "deleted_at", "email", "last_active_at", "name", "notes", "phone", "tenant_id", "total_orders", "updated_at" },
                values: new object[] { new Guid("04c79c52-95c2-674e-c0eb-341b17ba01d6"), "Stanley", "Alexandria", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Youssef Hany", null, "+20 111 222 3399", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 1, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "address", "city", "created_at", "deleted_at", "email", "last_active_at", "name", "notes", "phone", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("29194b87-6255-5598-7265-b56a1871d5ce"), null, null, new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Aya Gamal", null, null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("33ae2ee3-c098-260f-0b96-fde13fffaf57"), "Haram", "Giza", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, new DateTimeOffset(new DateTime(2026, 7, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Heba Mostafa", "Soft deleted customer.", "+20 155 123 4567", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "address", "city", "created_at", "deleted_at", "email", "last_active_at", "name", "notes", "phone", "tenant_id", "total_orders", "updated_at" },
                values: new object[,]
                {
                    { new Guid("8a86732a-57b8-b18d-11d7-b332d2eadcb3"), "12 Abbas El Akkad, Nasr City", "Cairo", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "nourhan.ali@example.com", new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Nourhan Ali", "VIP customer, likes black dresses.", "+20 100 555 1122", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 3, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("de1110bc-e553-890a-d226-13b89c26a45d"), "Smouha", "Alexandria", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "dina@example.com", new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Dina Adel", null, "+20 122 444 8899", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 2, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("e9651d81-18b8-941c-99b2-b1d122f4b3e7"), "18 Syria St, Mohandessin", "Giza", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Menna Samir", "Price sensitive.", "+20 101 888 7744", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "address", "city", "created_at", "deleted_at", "email", "last_active_at", "name", "notes", "phone", "tenant_id", "updated_at" },
                values: new object[] { new Guid("eb44e064-5d89-b95d-215c-5d61bc23e253"), null, null, new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Malak Omar", null, null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "address", "city", "created_at", "deleted_at", "email", "last_active_at", "name", "notes", "phone", "tenant_id", "total_orders", "updated_at" },
                values: new object[] { new Guid("f09028dc-c230-88f0-0738-91ac7ff09966"), "90 Road 9, Maadi", "Cairo", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "karim.s@example.com", new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Karim Salah", "Same phone as Tenant A customer by design.", "+20 100 555 1122", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 2, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "address", "city", "created_at", "deleted_at", "email", "last_active_at", "name", "notes", "phone", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("f81d9d15-64a3-8d66-ff5c-743bc65da11e"), "Dokki", "Giza", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "farida@example.com", new DateTimeOffset(new DateTime(2026, 7, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Farida Nader", "Soft deleted customer.", "+20 120 777 4455", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("fdf32ef2-1240-0694-ab4d-6de382b27b98"), "Gleem", "Alexandria", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Rana Fouad", null, "+20 102 444 1010", new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "notifications",
                columns: new[] { "id", "created_at", "entity_id", "entity_type", "is_read", "message", "tenant_id", "title", "type", "user_id" },
                values: new object[] { new Guid("2715015b-a22b-f05f-ed9b-299574a68662"), new DateTimeOffset(new DateTime(2026, 7, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), "order", true, "ORD-2026-005 shipped.", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "Order shipped", "order_status_change", new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6") });

            migrationBuilder.InsertData(
                table: "notifications",
                columns: new[] { "id", "created_at", "entity_id", "entity_type", "message", "tenant_id", "title", "type", "user_id" },
                values: new object[,]
                {
                    { new Guid("2d6b6053-81ef-1201-cfd7-ab88d8ab8d5c"), new DateTimeOffset(new DateTime(2026, 7, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("7396828c-4ff5-8a6c-b34d-0c1fb0c361ab"), "channel", "Instagram token expired.", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "Reconnect Instagram", "channel_disconnected", new Guid("30fc5bba-1338-bf58-96ae-115ee149dbb6") },
                    { new Guid("ac0d25e3-4220-21f8-deb4-e0d6fab4c9df"), new DateTimeOffset(new DateTime(2026, 7, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("6765b3a8-e2df-941f-c215-2716a71f3644"), "order", "ORD-2026-001 needs review.", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "New order", "new_order", new Guid("29e72e97-579d-94f4-c2be-2687a808e167") }
                });

            migrationBuilder.InsertData(
                table: "notifications",
                columns: new[] { "id", "created_at", "entity_id", "entity_type", "is_read", "message", "tenant_id", "title", "type", "user_id" },
                values: new object[] { new Guid("b84b2589-90f1-af62-eac7-067dbb806592"), new DateTimeOffset(new DateTime(2026, 7, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), "conversation", true, "Menna has high unread count.", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "Follow up", "follow_up_needed", new Guid("29e72e97-579d-94f4-c2be-2687a808e167") });

            migrationBuilder.InsertData(
                table: "notifications",
                columns: new[] { "id", "created_at", "entity_id", "entity_type", "message", "tenant_id", "title", "type", "user_id" },
                values: new object[] { new Guid("ddf96584-abc6-1bf4-e4b3-29d47cf32a22"), new DateTimeOffset(new DateTime(2026, 7, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("2b85b49f-fb0b-aeed-e643-5edad007ba76"), "product_variant", "Black dress M is below threshold.", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "Low stock", "low_stock", new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6") });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "is_enabled", "metadata", "tenant_id", "updated_at" },
                values: new object[] { new Guid("30f30a64-4c30-cbbd-964b-f70c7d192c22"), "kanban_board", true, null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "metadata", "tenant_id", "updated_at" },
                values: new object[] { new Guid("42524d0d-8183-ccd1-9e32-f93b235bed35"), "ai_auto_tagging", null, new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "is_enabled", "metadata", "tenant_id", "updated_at" },
                values: new object[] { new Guid("44c2f34c-6fb8-d39d-97ca-ebcd953f134b"), "csv_export", true, null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "metadata", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("67759faa-f971-4260-09dc-416f60de7cdd"), "kanban_board", null, new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("710057db-41ca-0bad-06b4-b584146df053"), "ai_auto_send", null, new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("7244349f-ee05-ff48-7f4b-ba9fb12bb0e0"), "csv_export", null, new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "is_enabled", "metadata", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("7b714c17-e370-5316-87d5-ffdacd421485"), "csv_export", true, null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("95e4ae0c-2e1c-baf3-9498-37ba013cb1f8"), "ai_reply_suggestions", true, "{\"monthly_token_budget\":500000,\"min_confidence\":0.75}", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("a1bd0c17-bd99-0823-0b9d-265c5a7fe6ae"), "ai_order_extraction", true, null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "metadata", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("a852d345-9d20-b5af-3d5a-61ba7d8ca340"), "ai_order_extraction", null, new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("bf5d3424-6355-cd59-2974-31883b159fb7"), "ai_auto_send", null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "is_enabled", "metadata", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("c4a3225c-1dd5-b8ba-1bab-83cf6cb7721f"), "kanban_board", true, null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("c89c88f1-c622-4eef-dfd2-656aa3f759b1"), "ai_order_extraction", true, null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "metadata", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("d55b9d8b-82a1-b220-06ce-ed23aa6f776a"), "ai_profile_building", null, new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("dafa3b18-3407-3c95-b421-55685c966518"), "ai_reply_suggestions", "{\"monthly_token_budget\":500000,\"min_confidence\":0.75}", new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "is_enabled", "metadata", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("dea4ee7e-8eb4-1f24-4948-d7771ebb88bb"), "ai_profile_building", true, null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("e12f35e3-0917-5f43-2f2a-070a9171fdcc"), "ai_auto_tagging", true, null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "metadata", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("e9658a69-049e-162e-7a00-1c2df286b027"), "ai_auto_send", null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("eeb8177b-a8fb-66fc-f15f-471d8682b6d1"), "ai_auto_tagging", null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("f13aa31c-26e5-5f10-4d22-c9da6e1ab441"), "ai_profile_building", null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tenant_features",
                columns: new[] { "id", "feature_key", "is_enabled", "metadata", "tenant_id", "updated_at" },
                values: new object[] { new Guid("f6da6eb7-7f2b-a287-66cb-0ce7804597fa"), "ai_reply_suggestions", true, "{\"monthly_token_budget\":500000,\"min_confidence\":0.75}", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "tenant_memberships",
                columns: new[] { "id", "created_at", "created_by", "role", "status", "tenant_id", "updated_at", "updated_by", "user_id" },
                values: new object[,]
                {
                    { new Guid("19455486-d562-1dea-6a9c-83c60713f84a"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "owner", "active", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("30fc5bba-1338-bf58-96ae-115ee149dbb6") },
                    { new Guid("1dcc8909-aa69-cb7f-d227-a3d6c05d8ae1"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "owner", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6") },
                    { new Guid("23a0c4a6-af7a-fedd-5cb9-4ad6e5d3a539"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "viewer", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("30fc5bba-1338-bf58-96ae-115ee149dbb6") },
                    { new Guid("2b633559-b8e7-b396-6c42-016eac2dadbf"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "owner", "active", new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("7a5b3951-0102-bc72-63fa-634b76b8c709") },
                    { new Guid("3136c79f-78f5-4b80-f913-7bc3ad24c9e9"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "viewer", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("510b6ed1-63bc-304d-fa65-0a08b47328db") },
                    { new Guid("6e9c6a8c-9d9d-4b0f-05b9-a6d3549b31a6"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "agent", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167") },
                    { new Guid("6fbe113d-af9f-8dd1-a951-add71d765dd0"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "agent", "invited", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("f7b2df34-41ec-71ec-87d2-996961eba1f1") },
                    { new Guid("ceadf4d5-6a8f-4b8a-2c55-2a1b23f56e0d"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "agent", "suspended", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("834109dc-82b3-8b28-dffd-c5769aae6fbc") },
                    { new Guid("e02ae014-df10-f5c1-fdeb-2eee72ecbfaf"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "agent", "active", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7") }
                });

            migrationBuilder.InsertData(
                table: "conversations",
                columns: new[] { "id", "assigned_to", "channel_id", "channel_type", "created_at", "customer_channel_handle", "customer_id", "customer_name", "deleted_at", "instagram_thread_id", "last_message_at", "last_message_preview", "status", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("1cfd3f4a-f0bf-4a0c-ae04-bf20addec278"), null, new Guid("5f77eac1-7e79-f347-b277-78eec6895880"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "@nourhan_x", new Guid("8a86732a-57b8-b18d-11d7-b332d2eadcb3"), "Nourhan Ali", new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ig_thread_a_005", new DateTimeOffset(new DateTime(2026, 7, 1, 16, 23, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "hidden thread", "open", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("453340e0-2f1c-d762-3236-4a7eaf48f749"), null, new Guid("7396828c-4ff5-8a6c-b34d-0c1fb0c361ab"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "@youssef_h", new Guid("04c79c52-95c2-674e-c0eb-341b17ba01d6"), "Youssef Hany", null, "ig_thread_b_002", new DateTimeOffset(new DateTime(2026, 7, 1, 17, 6, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "خلاص confirmed", "resolved", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "conversations",
                columns: new[] { "id", "assigned_to", "channel_id", "channel_type", "created_at", "customer_channel_handle", "customer_id", "customer_name", "deleted_at", "instagram_thread_id", "last_message_at", "last_message_preview", "status", "tenant_id", "unread_count", "updated_at" },
                values: new object[,]
                {
                    { new Guid("472a73a6-5118-0875-6e51-3cbd85c1d1c8"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), new Guid("7396828c-4ff5-8a6c-b34d-0c1fb0c361ab"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "@malak.fit", new Guid("eb44e064-5d89-b95d-215c-5d61bc23e253"), "Malak Omar", null, "ig_thread_b_003", new DateTimeOffset(new DateTime(2026, 7, 1, 17, 26, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "تمام", "snoozed", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 1, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), null, new Guid("5f77eac1-7e79-f347-b277-78eec6895880"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "@menna_shops", new Guid("e9651d81-18b8-941c-99b2-b1d122f4b3e7"), "Menna Samir", null, "ig_thread_a_002", new DateTimeOffset(new DateTime(2026, 7, 1, 15, 35, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ممكن رقم الموبايل؟", "open", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 9, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("88fd006f-2621-45fd-bb2b-d72cbd068872"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new Guid("5f77eac1-7e79-f347-b277-78eec6895880"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "@aya.g", new Guid("29194b87-6255-5598-7265-b56a1871d5ce"), "Aya Gamal", null, "ig_thread_a_003", new DateTimeOffset(new DateTime(2026, 7, 1, 15, 49, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "تمام هنفكرك بكرة.", "snoozed", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "conversations",
                columns: new[] { "id", "assigned_to", "channel_id", "channel_type", "created_at", "customer_channel_handle", "customer_id", "customer_name", "deleted_at", "instagram_thread_id", "last_message_at", "last_message_preview", "status", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("9ec18e95-bfce-5886-66a7-4356cb7baeb7"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), new Guid("5f77eac1-7e79-f347-b277-78eec6895880"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "@dina_alex", new Guid("de1110bc-e553-890a-d226-13b89c26a45d"), "Dina Adel", null, "ig_thread_a_004", new DateTimeOffset(new DateTime(2026, 7, 1, 16, 9, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "اللون تحفة", "resolved", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new Guid("5f77eac1-7e79-f347-b277-78eec6895880"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "@nourhan_x", new Guid("8a86732a-57b8-b18d-11d7-b332d2eadcb3"), "Nourhan Ali", null, "ig_thread_a_001", new DateTimeOffset(new DateTime(2026, 7, 1, 15, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "تمام هطلب واحد على مدينة نصر", "open", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "conversations",
                columns: new[] { "id", "assigned_to", "channel_id", "channel_type", "created_at", "customer_channel_handle", "customer_id", "customer_name", "deleted_at", "instagram_thread_id", "last_message_at", "last_message_preview", "status", "tenant_id", "unread_count", "updated_at" },
                values: new object[] { new Guid("fcf6acf2-94d3-8be4-0dae-dbf0218b8365"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), new Guid("7396828c-4ff5-8a6c-b34d-0c1fb0c361ab"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "@karim.streetwear", new Guid("f09028dc-c230-88f0-0738-91ac7ff09966"), "Karim Salah", null, "ig_thread_b_001", new DateTimeOffset(new DateTime(2026, 7, 1, 16, 49, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "الرسالة دي فشلت", "open", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 3, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "customer_channels",
                columns: new[] { "id", "channel_type", "created_at", "customer_id", "external_channel_id", "tenant_id", "username" },
                values: new object[,]
                {
                    { new Guid("0d66026f-bb6b-0765-b400-9f2b0c294bf4"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("29194b87-6255-5598-7265-b56a1871d5ce"), "ig_user_a_003", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "@aya.g" },
                    { new Guid("1423115b-42d5-4319-4a28-c00dbe15069a"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f09028dc-c230-88f0-0738-91ac7ff09966"), "ig_user_b_001", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "@karim.streetwear" },
                    { new Guid("3328da60-9f5a-2a6d-028f-f99afa5e69a1"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("8a86732a-57b8-b18d-11d7-b332d2eadcb3"), "ig_user_a_001", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "@nourhan_x" },
                    { new Guid("5a5e1d45-0f85-f212-1f7a-a3cfa397837a"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f81d9d15-64a3-8d66-ff5c-743bc65da11e"), "ig_user_b_004", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "@farida_old" },
                    { new Guid("5fff0dd3-82d1-b8d9-9c59-7d670bc00e59"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("de1110bc-e553-890a-d226-13b89c26a45d"), "ig_user_a_004", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "@dina_alex" },
                    { new Guid("92b50e87-a785-f4b9-8a17-0f7c1550bf30"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("33ae2ee3-c098-260f-0b96-fde13fffaf57"), "ig_user_a_005", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "@heba_old" },
                    { new Guid("9bd8869e-615c-b2f6-efa7-a8329e3ae15c"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("fdf32ef2-1240-0694-ab4d-6de382b27b98"), "ig_user_c_001", new Guid("228b01c3-3346-d735-3316-25fb1e10a52e"), "@rana.access" },
                    { new Guid("b1621ac8-fd56-b951-87d3-b4dcee6a09f4"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("eb44e064-5d89-b95d-215c-5d61bc23e253"), "ig_user_b_003", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "@malak.fit" },
                    { new Guid("bb221583-6018-15d6-ff87-b62564712f41"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("e9651d81-18b8-941c-99b2-b1d122f4b3e7"), "ig_user_a_002", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "@menna_shops" },
                    { new Guid("f351c9bf-76ae-fcd8-3610-ddd703787b22"), "instagram", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("04c79c52-95c2-674e-c0eb-341b17ba01d6"), "ig_user_b_002", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "@youssef_h" }
                });

            migrationBuilder.InsertData(
                table: "customer_tag_relations",
                columns: new[] { "customer_id", "tag_id", "ai_confidence", "applied_at", "source", "tenant_id" },
                values: new object[,]
                {
                    { new Guid("04c79c52-95c2-674e-c0eb-341b17ba01d6"), new Guid("e0d682f2-4c3b-cd4f-54bc-6927c8c71747"), 0.812m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ai", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("8a86732a-57b8-b18d-11d7-b332d2eadcb3"), new Guid("77774f0e-5902-49fd-38cb-5e0a23d61518"), null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "manual", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("e9651d81-18b8-941c-99b2-b1d122f4b3e7"), new Guid("00c63254-a164-005d-02dd-47e8055bf6fe"), 0.870m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ai", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("f09028dc-c230-88f0-0738-91ac7ff09966"), new Guid("6300053b-1a30-1c53-940b-de79b6c8ac23"), null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "manual", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "assigned_to", "auto_send_status", "city", "confirmation_sent_at", "conversation_id", "created_at", "created_by", "current_state", "customer_id", "exported_at", "order_number", "phone", "shipping_address", "source_type", "special_instructions", "tenant_id", "total_amount", "undo_deadline", "updated_at", "updated_by" },
                values: new object[,]
                {
                    { new Guid("15dc764c-716e-7289-4ce8-cff5ae588a54"), null, null, "Cairo", null, null, new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "cancelled", new Guid("e9651d81-18b8-941c-99b2-b1d122f4b3e7"), null, "ORD-2026-006", "+20 100 555 1122", "Nasr City, Cairo", "manual", null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 700m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("4acbe5f4-79da-4d59-e672-7a7be0c2899d"), null, null, "Cairo", null, null, new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "cancelled", new Guid("f09028dc-c230-88f0-0738-91ac7ff09966"), null, "ORD-2026-003", "+20 111 222 3399", "Maadi, Cairo", "manual", null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 1290m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("cbc16269-2b85-fa12-a76b-9e888c31ffa5"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), null, "Cairo", null, null, new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "preparing", new Guid("de1110bc-e553-890a-d226-13b89c26a45d"), new DateTimeOffset(new DateTime(2026, 7, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ORD-2026-003", "+20 100 555 1122", "Nasr City, Cairo", "manual", null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1850m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") }
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "id", "base_price", "category_id", "created_at", "created_by", "deleted_at", "description", "name", "status", "tenant_id", "updated_at", "updated_by" },
                values: new object[,]
                {
                    { new Guid("0a3e3aec-2121-1124-6eb8-21d04443fc21"), 420m, new Guid("36e35d6f-ae6b-e717-1dbc-2ed56c1507b2"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, null, "Old Drop Tee", "inactive", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("1bd33fca-220b-7e21-0b91-75f602bbe11d"), 1450m, new Guid("9200266a-db97-28b5-efe2-5bba591a1913"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Elegant evening dress.", "Black Satin Dress", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("1c3b4efe-47b2-f1c9-b809-c7efd71ad7a1"), 1200m, new Guid("40272b98-85a2-2ab4-03ad-4179661ef176"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, null, "Old Cut Abaya", "inactive", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("61600635-df2e-f6a1-50c5-c8401cf59776"), 500m, new Guid("9200266a-db97-28b5-efe2-5bba591a1913"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Deleted Test Product", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("7f90d5ee-7564-02e9-45ba-73b0f14f27b1"), 350m, new Guid("726e2c86-0a00-75ae-4753-4268b86ae75c"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, null, "Street Logo Cap", "draft", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("8b1d655a-47d4-d772-d55d-bc67026b9491"), 1250m, new Guid("5968c750-2df7-dcee-1c35-4a0c0b527b5d"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Heavy cotton hoodie.", "Oversized Cairo Hoodie", "active", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("9e6a0c83-6bab-6d00-0817-85d5dfca6fe9"), 220m, new Guid("381b4ea9-e5ee-dc82-4ef9-06177165f57f"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, null, "Chiffon Scarf", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("babcb44f-bf5e-125c-275f-2555c8eabd58"), 980m, new Guid("9200266a-db97-28b5-efe2-5bba591a1913"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Coming soon.", "Summer Floral Dress", "draft", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("bfd0921a-9a09-5962-c29a-3a0d6ff6c77e"), 1850m, new Guid("40272b98-85a2-2ab4-03ad-4179661ef176"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Lightweight abaya with handmade embroidery.", "Embroidered Abaya", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("db83e51b-54ac-4998-4d99-6cb534c48883"), 520m, new Guid("36e35d6f-ae6b-e717-1dbc-2ed56c1507b2"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Unisex tee.", "Downtown Graphic Tee", "active", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") }
                });

            migrationBuilder.InsertData(
                table: "conversation_tag_relations",
                columns: new[] { "conversation_id", "tag_id", "ai_confidence", "applied_at", "source", "tenant_id" },
                values: new object[,]
                {
                    { new Guid("472a73a6-5118-0875-6e51-3cbd85c1d1c8"), new Guid("104712c3-031b-1213-6da8-09f1f69d01be"), 0.777m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ai", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), new Guid("f9aa1f73-5377-c6db-3905-539d007fbea6"), null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "manual", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new Guid("e69d9294-1c89-58c9-1edc-9c5aee908131"), 0.904m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ai", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("fcf6acf2-94d3-8be4-0dae-dbf0218b8365"), new Guid("3c165f81-ab59-1648-6da7-2bd38ab1b911"), null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "manual", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") }
                });

            migrationBuilder.InsertData(
                table: "messages",
                columns: new[] { "id", "channel_message_id", "client_message_id", "content", "content_type", "conversation_id", "created_at", "delivery_status", "last_error", "metadata", "sender_id", "sender_type", "tenant_id" },
                values: new object[,]
                {
                    { new Guid("04957058-0c1b-bfe8-7f38-f847a53eab01"), "demo_a-conv-4-msg-1", null, "وصل الأوردر شكرا", "text", new Guid("9ec18e95-bfce-5886-66a7-4356cb7baeb7"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("071b3d6d-502d-9a8a-a684-3ce5df4c7d73"), "demo_a-conv-3-msg-2", null, "أيوه متاحة M و L.", "text", new Guid("88fd006f-2621-45fd-bb2b-d72cbd068872"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 43, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, null, new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), "agent", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("0be7d09a-eace-c6e4-f0cf-7630dcb633e5"), "demo_a-conv-1-msg-3", null, "طب ينفع أشوف صورة؟", "text", new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 6, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("0dd5dab2-aa5b-7b3c-09c9-03c56a5507eb"), "demo_a-conv-2-msg-5", null, "عايزاهم على الهرم", "text", new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 32, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") }
                });

            migrationBuilder.InsertData(
                table: "messages",
                columns: new[] { "id", "ai_generated", "channel_message_id", "client_message_id", "content", "content_type", "conversation_id", "created_at", "delivery_status", "last_error", "metadata", "sender_id", "sender_type", "tenant_id" },
                values: new object[] { new Guid("118f8acd-9067-b663-e0b0-4486f008a194"), true, "demo_a-conv-1-msg-5", null, "أكيد، وده اقتراح AI: المقاس M مناسب لو بتحبي regular fit.", "text", new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 12, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, "{\"suggestion_id\":\"demo-ai\"}", null, "ai", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") });

            migrationBuilder.InsertData(
                table: "messages",
                columns: new[] { "id", "channel_message_id", "client_message_id", "content", "content_type", "conversation_id", "created_at", "delivery_status", "last_error", "metadata", "sender_id", "sender_type", "tenant_id" },
                values: new object[,]
                {
                    { new Guid("2524dac0-e55f-519e-5ed5-0d2f874b0e26"), "demo_b-conv-3-msg-1", null, "new drop emta?", "text", new Guid("472a73a6-5118-0875-6e51-3cbd85c1d1c8"), new DateTimeOffset(new DateTime(2026, 7, 1, 17, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("280b5073-1133-95a5-570d-a10ef27a88ea"), "demo_b-conv-1-msg-2", null, "Yes متاح بس آخر قطعة.", "text", new Guid("fcf6acf2-94d3-8be4-0dae-dbf0218b8365"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 43, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, null, new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), "agent", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("2f5bd9d8-7224-1895-7017-a060d023b165"), "demo_a-conv-2-msg-1", null, "3ayza a3raf el sizes elly 3andak", "text", new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("40f0a4bd-0ad7-0cbf-c7ac-63dabeb8ffca"), "demo_a-conv-3-msg-3", null, "هفكر وارجعلكم بكرة", "text", new Guid("88fd006f-2621-45fd-bb2b-d72cbd068872"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 46, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") }
                });

            migrationBuilder.InsertData(
                table: "messages",
                columns: new[] { "id", "ai_generated", "channel_message_id", "client_message_id", "content", "content_type", "conversation_id", "created_at", "delivery_status", "last_error", "metadata", "sender_id", "sender_type", "tenant_id" },
                values: new object[] { new Guid("4a0a7070-6df3-88d6-63cd-bdc17565008c"), true, "demo_b-conv-3-msg-2", null, "قريب جدا، هنبلغك أول ما ينزل.", "text", new Guid("472a73a6-5118-0875-6e51-3cbd85c1d1c8"), new DateTimeOffset(new DateTime(2026, 7, 1, 17, 23, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "pending", null, "{\"suggestion_id\":\"demo-ai\"}", null, "ai", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") });

            migrationBuilder.InsertData(
                table: "messages",
                columns: new[] { "id", "channel_message_id", "client_message_id", "content", "content_type", "conversation_id", "created_at", "delivery_status", "last_error", "metadata", "sender_id", "sender_type", "tenant_id" },
                values: new object[,]
                {
                    { new Guid("4b9a6cec-2ec5-dc1f-93cc-75115ab19595"), "demo_a-conv-4-msg-3", null, "[video]", "video", new Guid("9ec18e95-bfce-5886-66a7-4356cb7baeb7"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 6, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("4deb1bf9-88b4-d005-17f7-71bac16680ba"), "demo_a-conv-1-msg-2", null, "الفستان الأسود 1450 جنيه ومتاح M.", "text", new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 3, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, null, new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), "agent", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("4e11d2b9-726b-41c1-eccc-0fe66021967f"), "demo_b-conv-1-msg-3", null, "تمام احجزهولي", "text", new Guid("fcf6acf2-94d3-8be4-0dae-dbf0218b8365"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 46, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("5ab59662-cd83-6554-900a-6d516c12c588"), "demo_b-conv-1-msg-4", null, "الرسالة دي فشلت", "text", new Guid("fcf6acf2-94d3-8be4-0dae-dbf0218b8365"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 49, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "failed", null, null, new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), "agent", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("752cffb4-8e70-f44e-816f-c82f971b851a"), "demo_a-conv-1-msg-1", null, "عايزة الفستان الأسود مقاس M بكام؟", "text", new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("794e315d-039a-bfef-d1c9-a2f11a28fe45"), "demo_a-conv-4-msg-4", null, "اللون تحفة", "text", new Guid("9ec18e95-bfce-5886-66a7-4356cb7baeb7"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 9, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("92bfc0b6-ad8c-0334-e584-1ce80e447c67"), "demo_b-conv-1-msg-1", null, "el hoodie grey fe L?", "text", new Guid("fcf6acf2-94d3-8be4-0dae-dbf0218b8365"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 40, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") }
                });

            migrationBuilder.InsertData(
                table: "messages",
                columns: new[] { "id", "ai_generated", "channel_message_id", "client_message_id", "content", "content_type", "conversation_id", "created_at", "delivery_status", "last_error", "metadata", "sender_id", "sender_type", "tenant_id" },
                values: new object[] { new Guid("9633ea20-7526-5c85-5c82-dcdee5e09e97"), true, "demo_a-conv-2-msg-2", null, "فيه S و M و L.", "text", new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 23, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, "{\"suggestion_id\":\"demo-ai\"}", null, "ai", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") });

            migrationBuilder.InsertData(
                table: "messages",
                columns: new[] { "id", "channel_message_id", "client_message_id", "content", "content_type", "conversation_id", "created_at", "delivery_status", "last_error", "metadata", "sender_id", "sender_type", "tenant_id" },
                values: new object[,]
                {
                    { new Guid("972ecd3f-94c4-e364-31d6-d2c21f35c0f5"), "demo_a-conv-4-msg-2", null, "مبسوطين إنها عجبتك.", "text", new Guid("9ec18e95-bfce-5886-66a7-4356cb7baeb7"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 3, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, null, new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), "agent", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("9c50dee9-52eb-d0d8-ce1d-e64ff0ee79e4"), "demo_a-conv-2-msg-6", null, "ممكن رقم الموبايل؟", "text", new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 35, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, null, new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), "agent", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("a251fee7-4c2d-958e-c583-54d577ed5eb5"), "demo_b-conv-2-msg-2", null, "متاح S و M.", "text", new Guid("453340e0-2f1c-d762-3236-4a7eaf48f749"), new DateTimeOffset(new DateTime(2026, 7, 1, 17, 3, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, null, new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), "agent", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("a6a79295-8683-ed8f-8713-daa045679367"), "demo_a-conv-5-msg-1", null, "test deleted conversation", "text", new Guid("1cfd3f4a-f0bf-4a0c-ae04-bf20addec278"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("a9401af1-ad2f-5d39-aef0-65b358f7a77f"), "demo_a-conv-3-msg-4", null, "تمام هنفكرك بكرة.", "text", new Guid("88fd006f-2621-45fd-bb2b-d72cbd068872"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 49, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "sent", null, null, new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), "agent", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("a9aafd7e-2d4a-bd81-60fe-75fff976ea77"), "demo_b-conv-2-msg-3", null, "خلاص confirmed", "text", new Guid("453340e0-2f1c-d762-3236-4a7eaf48f749"), new DateTimeOffset(new DateTime(2026, 7, 1, 17, 6, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("ab00ab5a-ce15-e8ac-a439-31e3e2cc547e"), "demo_a-conv-2-msg-3", null, "el black dress", "text", new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 26, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("b99ec54d-d319-f366-dd2e-de620795d001"), "demo_a-conv-3-msg-1", null, "فيه عبايات navy؟", "text", new Guid("88fd006f-2621-45fd-bb2b-d72cbd068872"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 40, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("bd7c37fe-dd4c-0337-42ee-1eceb1f097e3"), "demo_b-conv-3-msg-3", null, "تمام", "text", new Guid("472a73a6-5118-0875-6e51-3cbd85c1d1c8"), new DateTimeOffset(new DateTime(2026, 7, 1, 17, 26, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("c41574eb-582a-d6ce-2a7f-03d01add1bb1"), "demo_a-conv-5-msg-2", null, "hidden thread", "text", new Guid("1cfd3f4a-f0bf-4a0c-ae04-bf20addec278"), new DateTimeOffset(new DateTime(2026, 7, 1, 16, 23, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, null, new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), "agent", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("da86f6a7-f448-10f3-f072-5f1a5cd1e3de"), "demo_a-conv-1-msg-6", null, "تمام هطلب واحد على مدينة نصر", "text", new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("eadf6513-7812-f3e6-0ac7-2eaa8d8118b5"), "demo_a-conv-2-msg-4", null, "w lw 2ata3ten?", "text", new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 29, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") },
                    { new Guid("fb106fa3-affd-1a6e-3e8e-755054324ad9"), "demo_b-conv-2-msg-1", null, "عايز التيشيرت الأبيض", "text", new Guid("453340e0-2f1c-d762-3236-4a7eaf48f749"), new DateTimeOffset(new DateTime(2026, 7, 1, 17, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "read", null, null, null, "customer", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e") },
                    { new Guid("fc735478-0f12-8e55-c567-6820dee5cb96"), "demo_a-conv-1-msg-4", null, "[image]", "image", new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new DateTimeOffset(new DateTime(2026, 7, 1, 15, 9, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", null, null, new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), "agent", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326") }
                });

            migrationBuilder.InsertData(
                table: "order_items",
                columns: new[] { "id", "created_at", "order_id", "product_name", "product_variant_size_stock_id", "quantity", "size_label", "subtotal", "tenant_id", "unit_price", "updated_at", "variant_label" },
                values: new object[] { new Guid("4decd720-6427-fea1-088a-3c64e5ec7b73"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("15dc764c-716e-7289-4ce8-cff5ae588a54"), "Custom Phone Order", null, 1, null, 700m, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 700m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null });

            migrationBuilder.InsertData(
                table: "order_status_history",
                columns: new[] { "id", "changed_by", "created_at", "from_status", "note", "order_id", "tenant_id", "to_status" },
                values: new object[,]
                {
                    { new Guid("4d9166f7-1d49-4d07-d8ec-240e2d282b47"), null, new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("4acbe5f4-79da-4d59-e672-7a7be0c2899d"), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "received" },
                    { new Guid("5010fdef-9bd2-a74b-3548-13b4e70b06b1"), null, new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("15dc764c-716e-7289-4ce8-cff5ae588a54"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "received" },
                    { new Guid("6cc4d41a-25cd-61c8-b2a5-bd494fb3f9bc"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("cbc16269-2b85-fa12-a76b-9e888c31ffa5"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "received" },
                    { new Guid("70621b15-2371-a6b0-98bf-680ec082553e"), null, new DateTimeOffset(new DateTime(2026, 7, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "العميل غيّر رأيه", new Guid("15dc764c-716e-7289-4ce8-cff5ae588a54"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "cancelled" },
                    { new Guid("97905734-c044-74e4-f661-8085e5222303"), null, new DateTimeOffset(new DateTime(2026, 7, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Customer changed size twice.", new Guid("4acbe5f4-79da-4d59-e672-7a7be0c2899d"), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "cancelled" },
                    { new Guid("b8cde5eb-c587-0999-2974-f9b06aae4fc0"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), new DateTimeOffset(new DateTime(2026, 7, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", null, new Guid("cbc16269-2b85-fa12-a76b-9e888c31ffa5"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "preparing" },
                    { new Guid("d5f8361e-74af-f8d0-8768-e93ace80d4da"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), new DateTimeOffset(new DateTime(2026, 7, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", null, new Guid("cbc16269-2b85-fa12-a76b-9e888c31ffa5"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "confirmed" }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "assigned_to", "auto_send_status", "city", "confirmation_sent", "confirmation_sent_at", "conversation_id", "created_at", "created_by", "current_state", "customer_id", "exported_at", "order_number", "phone", "shipping_address", "source_type", "special_instructions", "tenant_id", "total_amount", "undo_deadline", "updated_at", "updated_by" },
                values: new object[,]
                {
                    { new Guid("216588ed-2a05-67d0-3c95-9e2837210896"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), null, "Cairo", true, new DateTimeOffset(new DateTime(2026, 7, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("453340e0-2f1c-d762-3236-4a7eaf48f749"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "shipped", new Guid("04c79c52-95c2-674e-c0eb-341b17ba01d6"), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ORD-2026-002", "+20 111 222 3399", "Maadi, Cairo", "manual", null, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 1040m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("53332c45-f4bb-b2f9-feb0-f6425be5bde8"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), null, "Cairo", true, new DateTimeOffset(new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("9ec18e95-bfce-5886-66a7-4356cb7baeb7"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "ready", new Guid("8a86732a-57b8-b18d-11d7-b332d2eadcb3"), null, "ORD-2026-004", "+20 100 555 1122", "Nasr City, Cairo", "customer_initiated", "Call before delivery.", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 660m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "assigned_to", "auto_send_status", "city", "confirmation_sent", "confirmation_sent_at", "confirmed_by_ai", "conversation_id", "created_at", "created_by", "current_state", "customer_id", "exported_at", "order_number", "phone", "shipping_address", "source_type", "special_instructions", "tenant_id", "total_amount", "undo_deadline", "updated_at", "updated_by" },
                values: new object[] { new Guid("6765b3a8-e2df-941f-c215-2716a71f3644"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), null, "Cairo", true, new DateTimeOffset(new DateTime(2026, 7, 7, 4, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, new Guid("de699e7b-778e-fe20-1496-c707bf6a2a48"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "received", new Guid("8a86732a-57b8-b18d-11d7-b332d2eadcb3"), null, "ORD-2026-001", "+20 100 555 1122", "Nasr City, Cairo", "ai_extracted", "Call before delivery.", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1450m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "assigned_to", "auto_send_status", "city", "confirmation_sent_at", "conversation_id", "created_at", "created_by", "current_state", "customer_id", "exported_at", "order_number", "phone", "shipping_address", "source_type", "special_instructions", "tenant_id", "total_amount", "undo_deadline", "updated_at", "updated_by" },
                values: new object[] { new Guid("b51a8243-04d2-cb7a-a3e0-17c9980abdd1"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), null, "Cairo", null, new Guid("fcf6acf2-94d3-8be4-0dae-dbf0218b8365"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "received", new Guid("f09028dc-c230-88f0-0738-91ac7ff09966"), null, "ORD-2026-001", "+20 111 222 3399", "Maadi, Cairo", "customer_initiated", "Call before delivery.", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 1250m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "assigned_to", "auto_send_status", "city", "confirmation_sent", "confirmation_sent_at", "conversation_id", "created_at", "created_by", "current_state", "customer_id", "exported_at", "order_number", "phone", "shipping_address", "source_type", "special_instructions", "tenant_id", "total_amount", "undo_deadline", "updated_at", "updated_by" },
                values: new object[] { new Guid("d8223be6-25a7-4b2f-cd93-065d8ebc63ee"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), null, "Cairo", true, new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5152be82-7518-9a8c-dc6a-6b1624a5b396"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "confirmed", new Guid("e9651d81-18b8-941c-99b2-b1d122f4b3e7"), null, "ORD-2026-002", "+20 100 555 1122", "Nasr City, Cairo", "customer_initiated", "Call before delivery.", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 2900m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "assigned_to", "auto_send_status", "city", "confirmation_sent_at", "conversation_id", "created_at", "created_by", "current_state", "customer_id", "exported_at", "order_number", "phone", "shipping_address", "source_type", "special_instructions", "tenant_id", "total_amount", "undo_deadline", "updated_at", "updated_by" },
                values: new object[] { new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), null, "Cairo", null, new Guid("9ec18e95-bfce-5886-66a7-4356cb7baeb7"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), "shipped", new Guid("de1110bc-e553-890a-d226-13b89c26a45d"), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ORD-2026-005", "+20 100 555 1122", "Nasr City, Cairo", "manual", null, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1850m, null, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") });

            migrationBuilder.InsertData(
                table: "product_variants",
                columns: new[] { "id", "color", "created_at", "created_by", "deleted_at", "description", "images", "low_stock_threshold", "price", "product_id", "sku", "status", "tenant_id", "updated_at", "updated_by" },
                values: new object[,]
                {
                    { new Guid("17813244-767b-5842-60e6-7d04c54bde34"), "Black", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Black colorway", "[]", 5, 1290m, new Guid("8b1d655a-47d4-d772-d55d-bc67026b9491"), "HD-BLK-001", "active", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("2b85b49f-fb0b-aeed-e643-5edad007ba76"), "Black", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Black colorway", "[{\"url\":\"https://cdn.tagerai.local/demo/black-dress-front.jpg\",\"is_primary\":true,\"sort_order\":0},{\"url\":\"https://cdn.tagerai.local/demo/black-dress-back.jpg\",\"is_primary\":false,\"sort_order\":1}]", 5, 1450m, new Guid("1bd33fca-220b-7e21-0b91-75f602bbe11d"), "DRS-BLK-001", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("46375d08-4231-c832-d7f0-018e6a483d85"), "Beige", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Beige colorway", "[]", 5, 220m, new Guid("9e6a0c83-6bab-6d00-0817-85d5dfca6fe9"), "SCF-BGE-001", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("60e082d5-028b-a45e-ec88-022e443c12ae"), "Burgundy", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Burgundy colorway", "[{\"url\":\"https://cdn.tagerai.local/demo/red-dress.jpg\",\"is_primary\":true,\"sort_order\":0}]", 5, 1490m, new Guid("1bd33fca-220b-7e21-0b91-75f602bbe11d"), "DRS-RED-001", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("87010623-848d-7dc1-5b38-6e581ed288d5"), "Floral", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Floral colorway", "[]", 5, 980m, new Guid("babcb44f-bf5e-125c-275f-2555c8eabd58"), "DRS-FLR-001", "draft", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("8d7ce364-f763-1488-e606-e8e58795eb5e"), "Navy", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Navy colorway", "[{\"url\":\"https://cdn.tagerai.local/demo/navy-abaya-front.jpg\",\"is_primary\":true,\"sort_order\":0},{\"url\":\"https://cdn.tagerai.local/demo/navy-abaya-back.jpg\",\"is_primary\":false,\"sort_order\":1}]", 5, 1850m, new Guid("bfd0921a-9a09-5962-c29a-3a0d6ff6c77e"), "ABY-NVY-001", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("a8d6276b-7333-228d-16b4-c862e2f371da"), "Black", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Black colorway", "[]", 5, 350m, new Guid("7f90d5ee-7564-02e9-45ba-73b0f14f27b1"), "CAP-BLK-001", "draft", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("ae759a4e-6ff5-50c4-519a-549f4ffb6465"), "Grey", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "Grey colorway", "[{\"url\":\"https://cdn.tagerai.local/demo/grey-hoodie-front.jpg\",\"is_primary\":true,\"sort_order\":0},{\"url\":\"https://cdn.tagerai.local/demo/grey-hoodie-back.jpg\",\"is_primary\":false,\"sort_order\":1}]", 5, 1250m, new Guid("8b1d655a-47d4-d772-d55d-bc67026b9491"), "HD-GRY-001", "active", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("d3fb10fb-e80a-60dd-7a37-27c484455501"), "White", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), null, "White colorway", "[]", 5, 520m, new Guid("db83e51b-54ac-4998-4d99-6cb534c48883"), "TEE-WHT-001", "active", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") },
                    { new Guid("ff30ba73-dd39-db0f-9d88-996d097b2a3e"), "Test", new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7"), new DateTimeOffset(new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Test colorway", "[]", 5, 500m, new Guid("61600635-df2e-f6a1-50c5-c8401cf59776"), "DEL-001", "active", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("f00463e9-99b1-8372-7075-1fb124154ff7") }
                });

            migrationBuilder.InsertData(
                table: "attachments",
                columns: new[] { "id", "created_at", "file_size", "message_id", "metadata", "mime_type", "tenant_id", "type", "updated_at", "url" },
                values: new object[,]
                {
                    { new Guid("b5d5562a-a3be-f824-457f-623b33ef6d39"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1812000, new Guid("4b9a6cec-2ec5-dc1f-93cc-75115ab19595"), "{\"duration_seconds\":12,\"width\":720,\"height\":1280}", "video/mp4", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "video", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "https://cdn.tagerai.local/demo/review.mp4" },
                    { new Guid("f6e176c9-57cb-6489-64ed-3de41004404a"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 248120, new Guid("fc735478-0f12-8e55-c567-6820dee5cb96"), "{\"width\":1200,\"height\":1600}", "image/jpeg", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "image", new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "https://cdn.tagerai.local/demo/black-dress.jpg" }
                });

            migrationBuilder.InsertData(
                table: "order_status_history",
                columns: new[] { "id", "changed_by", "created_at", "from_status", "note", "order_id", "tenant_id", "to_status" },
                values: new object[,]
                {
                    { new Guid("088649d9-454b-1d9e-e150-7c3f0a040907"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), new DateTimeOffset(new DateTime(2026, 7, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", null, new Guid("216588ed-2a05-67d0-3c95-9e2837210896"), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "confirmed" },
                    { new Guid("0eb84a1f-f124-8f87-e84b-dc89a4d4bc5a"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), new DateTimeOffset(new DateTime(2026, 7, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", null, new Guid("53332c45-f4bb-b2f9-feb0-f6425be5bde8"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "ready" },
                    { new Guid("36c17c0d-8b86-c3e4-d3ae-03a53f80c4f5"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), new DateTimeOffset(new DateTime(2026, 7, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", null, new Guid("216588ed-2a05-67d0-3c95-9e2837210896"), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "preparing" },
                    { new Guid("3b612e57-3fab-4ad3-4095-1a33df055521"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), new DateTimeOffset(new DateTime(2026, 7, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", null, new Guid("216588ed-2a05-67d0-3c95-9e2837210896"), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "ready" },
                    { new Guid("3fb173d7-84f3-d1f6-bcae-52a96df74447"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new DateTimeOffset(new DateTime(2026, 7, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", null, new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "preparing" },
                    { new Guid("48bb8675-cf71-f14a-b06a-e628b61ba77d"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("b51a8243-04d2-cb7a-a3e0-17c9980abdd1"), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "received" },
                    { new Guid("57d081c2-fd9b-5621-e324-1c565cc39628"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new DateTimeOffset(new DateTime(2026, 7, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", null, new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "confirmed" }
                });

            migrationBuilder.InsertData(
                table: "order_status_history",
                columns: new[] { "id", "changed_by", "changed_by_ai", "created_at", "from_status", "note", "order_id", "tenant_id", "to_status" },
                values: new object[] { new Guid("8652af57-7205-448b-f2a2-ced6c3d4f0d6"), null, true, new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("6765b3a8-e2df-941f-c215-2716a71f3644"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "received" });

            migrationBuilder.InsertData(
                table: "order_status_history",
                columns: new[] { "id", "changed_by", "created_at", "from_status", "note", "order_id", "tenant_id", "to_status" },
                values: new object[,]
                {
                    { new Guid("8db34a5a-aa99-975b-b461-0fa1ffa36df8"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("d8223be6-25a7-4b2f-cd93-065d8ebc63ee"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "received" },
                    { new Guid("99fbb1b8-b0d1-23d9-5b82-ff8abeed9928"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new DateTimeOffset(new DateTime(2026, 7, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", null, new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "shipped" },
                    { new Guid("9cb6bff1-e31d-fb53-9eea-beb807a4b1be"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), new DateTimeOffset(new DateTime(2026, 7, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", null, new Guid("53332c45-f4bb-b2f9-feb0-f6425be5bde8"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "preparing" },
                    { new Guid("a42a4187-5bec-47e5-c515-953520a91296"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), new DateTimeOffset(new DateTime(2026, 7, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", null, new Guid("216588ed-2a05-67d0-3c95-9e2837210896"), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "shipped" },
                    { new Guid("ab907433-0a9b-8a72-bd3f-d96e33b3808f"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("53332c45-f4bb-b2f9-feb0-f6425be5bde8"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "received" },
                    { new Guid("c021c91b-aff9-979e-01ab-cf0cfa722242"), new Guid("af2cd913-51e6-c286-82d3-33c7052842d7"), new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("216588ed-2a05-67d0-3c95-9e2837210896"), new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), "received" },
                    { new Guid("c4e3c792-ab05-cc5b-e830-063ebcf46023"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "received" },
                    { new Guid("f0519a5f-846b-16a9-da57-8215861cb5d2"), new Guid("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"), new DateTimeOffset(new DateTime(2026, 7, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", null, new Guid("53332c45-f4bb-b2f9-feb0-f6425be5bde8"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "confirmed" },
                    { new Guid("f29e65b3-00c1-27fb-a5ac-4261f58964f9"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new DateTimeOffset(new DateTime(2026, 7, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", null, new Guid("d8223be6-25a7-4b2f-cd93-065d8ebc63ee"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "confirmed" },
                    { new Guid("f8b1af46-3497-7343-03a0-985fe37edd94"), new Guid("29e72e97-579d-94f4-c2be-2687a808e167"), new DateTimeOffset(new DateTime(2026, 7, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", null, new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), "ready" }
                });

            migrationBuilder.InsertData(
                table: "product_variant_size_stocks",
                columns: new[] { "id", "created_at", "product_variant_id", "size_label", "stock_quantity", "tenant_id", "updated_at" },
                values: new object[] { new Guid("2f79cba2-d913-fed0-921f-76d2c1289c2d"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("2b85b49f-fb0b-aeed-e643-5edad007ba76"), "S", 8, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "product_variant_size_stocks",
                columns: new[] { "id", "created_at", "product_variant_id", "size_label", "tenant_id", "updated_at" },
                values: new object[] { new Guid("4beb1718-5b98-c236-b1ba-349c4113b101"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("2b85b49f-fb0b-aeed-e643-5edad007ba76"), "L", new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "product_variant_size_stocks",
                columns: new[] { "id", "created_at", "product_variant_id", "size_label", "stock_quantity", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("71c74ef2-6b22-82f9-2d45-1ac17c3618e8"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("ae759a4e-6ff5-50c4-519a-549f4ffb6465"), "M", 7, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("744c4473-5f24-1673-62f6-5e92409dfd30"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("2b85b49f-fb0b-aeed-e643-5edad007ba76"), "M", 2, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("8814731e-9140-6bee-d288-4fb8600cbc32"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("46375d08-4231-c832-d7f0-018e6a483d85"), "One Size", 30, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "product_variant_size_stocks",
                columns: new[] { "id", "created_at", "product_variant_id", "size_label", "tenant_id", "updated_at" },
                values: new object[] { new Guid("91214e89-ac52-8002-3542-d0437a4530e7"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("17813244-767b-5842-60e6-7d04c54bde34"), "M", new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "product_variant_size_stocks",
                columns: new[] { "id", "created_at", "product_variant_id", "size_label", "stock_quantity", "tenant_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("9efa5172-a993-bef5-7630-b0cafe4cdac4"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("d3fb10fb-e80a-60dd-7a37-27c484455501"), "M", 20, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("ca277434-9e2f-6486-f5fc-cc47cda88af3"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("8d7ce364-f763-1488-e606-e8e58795eb5e"), "L", 10, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("ca405fd7-0d7e-e382-2c34-a783e778f257"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("60e082d5-028b-a45e-ec88-022e443c12ae"), "M", 12, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("d0d3ac2a-38ee-5757-135a-26827398d5bb"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("d3fb10fb-e80a-60dd-7a37-27c484455501"), "S", 18, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("d36e82f9-f55c-1d1d-c65c-c78cc1b71dc9"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("8d7ce364-f763-1488-e606-e8e58795eb5e"), "M", 4, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("f5a5b369-a15f-e17e-39d6-b9096f63acd8"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("ae759a4e-6ff5-50c4-519a-549f4ffb6465"), "L", 1, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "order_items",
                columns: new[] { "id", "created_at", "order_id", "product_name", "product_variant_size_stock_id", "quantity", "size_label", "subtotal", "tenant_id", "unit_price", "updated_at", "variant_label" },
                values: new object[,]
                {
                    { new Guid("26c970ff-15f7-a1dc-21d0-9d41d44cd0ba"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("4acbe5f4-79da-4d59-e672-7a7be0c2899d"), "Oversized Cairo Hoodie", new Guid("91214e89-ac52-8002-3542-d0437a4530e7"), 1, "M", 1290m, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 1290m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Black" },
                    { new Guid("39958189-6098-5569-6943-070ff4d88bbf"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("216588ed-2a05-67d0-3c95-9e2837210896"), "Downtown Graphic Tee", new Guid("9efa5172-a993-bef5-7630-b0cafe4cdac4"), 2, "M", 1040m, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 520m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "White" },
                    { new Guid("4c228b7f-8e2f-b43e-938a-3b6fc73128e3"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("b51a8243-04d2-cb7a-a3e0-17c9980abdd1"), "Oversized Cairo Hoodie", new Guid("f5a5b369-a15f-e17e-39d6-b9096f63acd8"), 1, "L", 1250m, new Guid("771fcb86-16bf-39ba-325f-7ab575dd937e"), 1250m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Grey" },
                    { new Guid("548bc17b-a926-9f1a-7766-e0425dd3d1b4"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("d8223be6-25a7-4b2f-cd93-065d8ebc63ee"), "Black Satin Dress", new Guid("2f79cba2-d913-fed0-921f-76d2c1289c2d"), 2, "S", 2900m, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1450m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Black" },
                    { new Guid("605b7ffa-233b-d494-ad35-6214aa0a4cd1"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("6765b3a8-e2df-941f-c215-2716a71f3644"), "Black Satin Dress", new Guid("744c4473-5f24-1673-62f6-5e92409dfd30"), 1, "M", 1450m, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1450m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Black" },
                    { new Guid("8d1debdd-98b5-ed67-9e00-53adf8894edf"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("cbc16269-2b85-fa12-a76b-9e888c31ffa5"), "Embroidered Abaya", new Guid("d36e82f9-f55c-1d1d-c65c-c78cc1b71dc9"), 1, "M", 1850m, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1850m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Navy" },
                    { new Guid("a103b446-8722-bb27-9fac-062682aa0ec9"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"), "Embroidered Abaya", new Guid("ca277434-9e2f-6486-f5fc-cc47cda88af3"), 1, "L", 1850m, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 1850m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Navy" },
                    { new Guid("b7b86990-7916-9b4a-1020-f400f149fa39"), new DateTimeOffset(new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("53332c45-f4bb-b2f9-feb0-f6425be5bde8"), "Chiffon Scarf", new Guid("8814731e-9140-6bee-d288-4fb8600cbc32"), 3, "One Size", 660m, new Guid("8fbc1a2a-9e19-4fae-62e9-189bb3c28326"), 220m, new DateTimeOffset(new DateTime(2026, 7, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Beige" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_activity_logs_tenant_created_at",
                table: "activity_logs",
                columns: new[] { "tenant_id", "created_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_activity_logs_tenant_entity",
                table: "activity_logs",
                columns: new[] { "tenant_id", "entity_type", "entity_id" });

            migrationBuilder.CreateIndex(
                name: "IX_activity_logs_tenant_id",
                table: "activity_logs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_activity_logs_tenant_user_created_at",
                table: "activity_logs",
                columns: new[] { "tenant_id", "user_id", "created_at" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "ix_activity_logs_user_id",
                table: "activity_logs",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_attachments_message_id",
                table: "attachments",
                column: "message_id");

            migrationBuilder.CreateIndex(
                name: "IX_attachments_tenant_id",
                table: "attachments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_categories_tenant_id",
                table: "categories",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_categories_tenant_name",
                table: "categories",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_channel_action_deliveries_channel_id",
                table: "channel_action_deliveries",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "ix_channel_action_deliveries_conversation_id",
                table: "channel_action_deliveries",
                column: "conversation_id");

            migrationBuilder.CreateIndex(
                name: "IX_channel_action_deliveries_processing",
                table: "channel_action_deliveries",
                columns: new[] { "status", "next_attempt_at", "created_at" });

            migrationBuilder.CreateIndex(
                name: "UX_channel_action_deliveries_active_action",
                table: "channel_action_deliveries",
                columns: new[] { "tenant_id", "conversation_id", "action_type" },
                unique: true,
                filter: "status IN ('pending', 'processing')");

            migrationBuilder.CreateIndex(
                name: "IX_channel_oauth_states_tenant_provider_expires",
                table: "channel_oauth_states",
                columns: new[] { "tenant_id", "provider", "expires_at" });

            migrationBuilder.CreateIndex(
                name: "ix_channel_oauth_states_user_id",
                table: "channel_oauth_states",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "UX_channel_oauth_states_state_hash",
                table: "channel_oauth_states",
                column: "state_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_channels_created_by",
                table: "channels",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_channels_tenant_id",
                table: "channels",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_channels_updated_by",
                table: "channels",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "UX_channels_type_external_account_active",
                table: "channels",
                columns: new[] { "type", "external_account_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_conversation_tag_relations_tag_id",
                table: "conversation_tag_relations",
                column: "tag_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversation_tag_relations_tenant_id",
                table: "conversation_tag_relations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversation_tags_created_by",
                table: "conversation_tags",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_conversation_tags_tenant_id",
                table: "conversation_tags",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversation_tags_tenant_name",
                table: "conversation_tags",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_conversation_tags_updated_by",
                table: "conversation_tags",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "ix_conversations_assigned_to",
                table: "conversations",
                column: "assigned_to");

            migrationBuilder.CreateIndex(
                name: "ix_conversations_channel_id",
                table: "conversations",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversations_customer_id",
                table: "conversations",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_tenant_assigned_to",
                table: "conversations",
                columns: new[] { "tenant_id", "assigned_to" });

            migrationBuilder.CreateIndex(
                name: "IX_conversations_tenant_channel_last_message_at_id",
                table: "conversations",
                columns: new[] { "tenant_id", "channel_id", "last_message_at", "id" },
                descending: new[] { false, false, true, true });

            migrationBuilder.CreateIndex(
                name: "IX_conversations_tenant_customer",
                table: "conversations",
                columns: new[] { "tenant_id", "customer_id" });

            migrationBuilder.CreateIndex(
                name: "IX_conversations_tenant_id",
                table: "conversations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_tenant_last_message_at_id",
                table: "conversations",
                columns: new[] { "tenant_id", "last_message_at", "id" },
                descending: new[] { false, true, true });

            migrationBuilder.CreateIndex(
                name: "IX_conversations_tenant_status_last_message_at",
                table: "conversations",
                columns: new[] { "tenant_id", "status", "last_message_at" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "UX_conversations_tenant_channel_instagram_thread_active",
                table: "conversations",
                columns: new[] { "tenant_id", "channel_id", "instagram_thread_id" },
                unique: true,
                filter: "instagram_thread_id IS NOT NULL AND deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_customer_channels_customer_id",
                table: "customer_channels",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_customer_channels_tenant_channel_external",
                table: "customer_channels",
                columns: new[] { "tenant_id", "channel_type", "external_channel_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_customer_channels_tenant_id",
                table: "customer_channels",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_customer_tag_relations_tag_id",
                table: "customer_tag_relations",
                column: "tag_id");

            migrationBuilder.CreateIndex(
                name: "IX_customer_tag_relations_tenant_id",
                table: "customer_tag_relations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_customer_tags_created_by",
                table: "customer_tags",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_customer_tags_tenant_id",
                table: "customer_tags",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_customer_tags_tenant_name",
                table: "customer_tags",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_customer_tags_updated_by",
                table: "customer_tags",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_customers_tenant_id",
                table: "customers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_customers_tenant_last_active_at",
                table: "customers",
                columns: new[] { "tenant_id", "last_active_at" });

            migrationBuilder.CreateIndex(
                name: "IX_customers_tenant_phone",
                table: "customers",
                columns: new[] { "tenant_id", "phone" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_invitations_accepted_by_user_id",
                table: "Invitations",
                column: "accepted_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_invitations_invited_by_user_id",
                table: "Invitations",
                column: "invited_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_invitations_tenant_id_email_status",
                table: "Invitations",
                columns: new[] { "tenant_id", "email", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_invitations_token_hash",
                table: "Invitations",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_message_dispatches_message_id",
                table: "message_dispatches",
                column: "message_id");

            migrationBuilder.CreateIndex(
                name: "IX_message_dispatches_provider_message",
                table: "message_dispatches",
                columns: new[] { "tenant_id", "provider_message_id" },
                filter: "provider_message_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_message_dispatches_message_kind",
                table: "message_dispatches",
                columns: new[] { "tenant_id", "message_id", "kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_message_product_attachments_message_id",
                table: "message_product_attachments",
                column: "message_id");

            migrationBuilder.CreateIndex(
                name: "IX_message_product_attachments_product",
                table: "message_product_attachments",
                columns: new[] { "tenant_id", "product_id" });

            migrationBuilder.CreateIndex(
                name: "ix_message_product_attachments_product_id",
                table: "message_product_attachments",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "UX_message_product_attachments_message_order",
                table: "message_product_attachments",
                columns: new[] { "tenant_id", "message_id", "sort_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_messages_conversation_id",
                table: "messages",
                column: "conversation_id");

            migrationBuilder.CreateIndex(
                name: "ix_messages_sender_id",
                table: "messages",
                column: "sender_id");

            migrationBuilder.CreateIndex(
                name: "IX_messages_tenant_channel_message",
                table: "messages",
                columns: new[] { "tenant_id", "channel_message_id" },
                filter: "channel_message_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_messages_tenant_conversation_created_at_id",
                table: "messages",
                columns: new[] { "tenant_id", "conversation_id", "created_at", "id" },
                descending: new[] { false, false, true, true });

            migrationBuilder.CreateIndex(
                name: "IX_messages_tenant_id",
                table: "messages",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "UX_messages_tenant_client_message",
                table: "messages",
                columns: new[] { "tenant_id", "client_message_id" },
                unique: true,
                filter: "client_message_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_messages_tenant_conversation_channel_message",
                table: "messages",
                columns: new[] { "tenant_id", "conversation_id", "channel_message_id" },
                unique: true,
                filter: "channel_message_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_dedup",
                table: "notifications",
                columns: new[] { "tenant_id", "user_id", "type", "entity_id", "notification_day" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notifications_tenant_id",
                table: "notifications",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_tenant_user_is_read",
                table: "notifications",
                columns: new[] { "tenant_id", "user_id", "is_read" });

            migrationBuilder.CreateIndex(
                name: "ix_notifications_user_id",
                table: "notifications",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_drafts_conversation_id",
                table: "order_drafts",
                column: "conversation_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_order_drafts_created_by",
                table: "order_drafts",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "ix_order_drafts_customer_id",
                table: "order_drafts",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_drafts_tenant_id",
                table: "order_drafts",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_drafts_updated_by",
                table: "order_drafts",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_order_id",
                table: "order_items",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_items_product_variant_size_stock_id",
                table: "order_items",
                column: "product_variant_size_stock_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_tenant_id",
                table: "order_items",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_status_history_changed_by",
                table: "order_status_history",
                column: "changed_by");

            migrationBuilder.CreateIndex(
                name: "IX_order_status_history_order_created_at",
                table: "order_status_history",
                columns: new[] { "order_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_order_status_history_tenant_id",
                table: "order_status_history",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_orders_assigned_to",
                table: "orders",
                column: "assigned_to");

            migrationBuilder.CreateIndex(
                name: "ix_orders_conversation_id",
                table: "orders",
                column: "conversation_id");

            migrationBuilder.CreateIndex(
                name: "ix_orders_created_by",
                table: "orders",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "ix_orders_customer_id",
                table: "orders",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_tenant_current_state",
                table: "orders",
                columns: new[] { "tenant_id", "current_state" });

            migrationBuilder.CreateIndex(
                name: "IX_orders_tenant_customer",
                table: "orders",
                columns: new[] { "tenant_id", "customer_id" });

            migrationBuilder.CreateIndex(
                name: "IX_orders_tenant_id",
                table: "orders",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_tenant_order_number",
                table: "orders",
                columns: new[] { "tenant_id", "order_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_orders_updated_by",
                table: "orders",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_product_embeddings_product_variant_id",
                table: "product_embeddings",
                column: "product_variant_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_embeddings_tenant_id",
                table: "product_embeddings",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_size_stocks_product_variant_id",
                table: "product_variant_size_stocks",
                column: "product_variant_id");

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_size_stocks_tenant_id",
                table: "product_variant_size_stocks",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_size_stocks_variant_size",
                table: "product_variant_size_stocks",
                columns: new[] { "product_variant_id", "size_label" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_product_variants_created_by",
                table: "product_variants",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_product_variants_product_id",
                table: "product_variants",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_product_variants_tenant_id",
                table: "product_variants",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_variants_updated_by",
                table: "product_variants",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "ix_products_category_id",
                table: "products",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_products_created_by",
                table: "products",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_products_tenant_id",
                table: "products",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_products_tenant_status",
                table: "products",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_products_updated_by",
                table: "products",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_created_by",
                table: "refresh_tokens",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_token",
                table: "refresh_tokens",
                column: "token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_updated_by",
                table: "refresh_tokens",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_id",
                table: "refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_role_claims_role_id",
                table: "role_claims",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "roles",
                column: "normalized_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tenant_features_tenant_feature_key",
                table: "tenant_features",
                columns: new[] { "tenant_id", "feature_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tenant_features_tenant_id",
                table: "tenant_features",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_memberships_created_by",
                table: "tenant_memberships",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_tenant_memberships_tenant_id",
                table: "tenant_memberships",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_tenant_memberships_tenant_user",
                table: "tenant_memberships",
                columns: new[] { "tenant_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tenant_memberships_updated_by",
                table: "tenant_memberships",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_memberships_user_id",
                table: "tenant_memberships",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenants_created_by",
                table: "tenants",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_tenants_slug",
                table: "tenants",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tenants_updated_by",
                table: "tenants",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "ix_user_claims_user_id",
                table: "user_claims",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_logins_user_id",
                table: "user_logins",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_role_id",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "users",
                column: "normalized_email");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "users",
                column: "normalized_user_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_webhook_deliveries_processing",
                table: "webhook_deliveries",
                columns: new[] { "status", "next_attempt_at", "received_at" });

            migrationBuilder.CreateIndex(
                name: "ix_webhook_deliveries_resolved_tenant_id",
                table: "webhook_deliveries",
                column: "resolved_tenant_id");

            migrationBuilder.CreateIndex(
                name: "UX_webhook_deliveries_provider_body_hash",
                table: "webhook_deliveries",
                columns: new[] { "provider", "body_hash" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activity_logs");

            migrationBuilder.DropTable(
                name: "attachments");

            migrationBuilder.DropTable(
                name: "channel_action_deliveries");

            migrationBuilder.DropTable(
                name: "channel_oauth_states");

            migrationBuilder.DropTable(
                name: "conversation_tag_relations");

            migrationBuilder.DropTable(
                name: "customer_channels");

            migrationBuilder.DropTable(
                name: "customer_tag_relations");

            migrationBuilder.DropTable(
                name: "Invitations");

            migrationBuilder.DropTable(
                name: "message_dispatches");

            migrationBuilder.DropTable(
                name: "message_product_attachments");

            migrationBuilder.DropTable(
                name: "notifications");

            migrationBuilder.DropTable(
                name: "order_drafts");

            migrationBuilder.DropTable(
                name: "order_items");

            migrationBuilder.DropTable(
                name: "order_status_history");

            migrationBuilder.DropTable(
                name: "product_embeddings");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "role_claims");

            migrationBuilder.DropTable(
                name: "tenant_features");

            migrationBuilder.DropTable(
                name: "tenant_memberships");

            migrationBuilder.DropTable(
                name: "user_claims");

            migrationBuilder.DropTable(
                name: "user_logins");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "user_tokens");

            migrationBuilder.DropTable(
                name: "webhook_deliveries");

            migrationBuilder.DropTable(
                name: "conversation_tags");

            migrationBuilder.DropTable(
                name: "customer_tags");

            migrationBuilder.DropTable(
                name: "messages");

            migrationBuilder.DropTable(
                name: "product_variant_size_stocks");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "product_variants");

            migrationBuilder.DropTable(
                name: "conversations");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "channels");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "tenants");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
