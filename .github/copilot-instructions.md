# Copilot Instructions

## Project Guidelines
- User enforces strict layered architecture: infrastructure class libraries (like DAL) must not reference `Microsoft.AspNetCore.App` framework reference.
- Use centralized, frontend-friendly hierarchical error codes (e.g., `Auth.Logout.RefreshToken.Required`) in a single constants class.