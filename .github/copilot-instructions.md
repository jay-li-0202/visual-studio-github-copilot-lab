## TinyShop

### General
- Keep the UI as simple as possible and use the project's existing Bootstrap patterns.
- Avoid custom UI frameworks and unnecessary custom styling.
- CSS should be in `.razor.css` files.
- Ignore code in all `*.md` files under the `lab` folder when making code suggestions.

### Images
- Frontend image URLs must use `ImagePrefix` from `Configuration["ImagePrefix"]`.
- Inject the configuration as `@inject IConfiguration Configuration` in Razor components.

### Backend
- The `Products` project is the backend API.
- Use .NET Minimal APIs and Entity Framework Core with the in-memory database.
- Follow the existing endpoint, routing, and OpenAPI metadata patterns.

### Frontend
- The `Store` project is a .NET 10 Blazor Server application.
- Use default Bootstrap styling.
- Use `ProductService` for product API calls and display loading, empty, and error states where appropriate.