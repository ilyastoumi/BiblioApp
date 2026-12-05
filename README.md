# BiblioApp

A small book-catalogue web app built with **ASP.NET Core MVC and Razor views** on .NET 10. Although the pages use `.cshtml` files, this project is MVC, not Razor Pages: requests are handled by controller actions, and views display the results.

## Run the application

Open `BiblioApp.slnx` in Visual Studio and press **F5**, or run this from the solution folder:

```powershell
dotnet run --project BiblioApp/BiblioApp.csproj
```

Open the local address printed in the terminal. The home page shows the catalogue summary; the navigation bar links to the full catalogue and a randomly selected book.

## How routing works here

`BiblioApp/Program.cs` registers the conventional route:

```text
{controller=Home}/{action=Index}/{id?}
```

The parts map to a controller, an action method, and an optional `id`. For example, `/Livres/Details/1` conventionally means the `Details` action of `LivresController` with `id` equal to `1`. The defaults make `/` go to `HomeController.Index`.

Some actions in `BiblioApp/Controllers/LivresController.cs` define attribute routes directly:

| URL | What it does |
| --- | --- |
| `/livres` | Shows the book catalogue (`Index`) |
| `/livre/1` | Shows details for book 1 (`Details`) |
| `/exporter` | Returns the catalogue as JSON |
| `/content` | Returns a plain-text message |
| `/Livres/Aleatoire` | Redirects to a random book's details |

The first four routes are written as `[HttpGet("...")]` attributes on their controller actions. `Aleatoire` has no route attribute, so it uses the conventional route.

### Add a new page

1. Add an action method to the appropriate controller. For example, `About` on `HomeController` can return `View()`.
2. Add its view under the matching folder and name it after the action: `BiblioApp/Views/Home/About.cshtml`.
3. Run the app and visit `/Home/About` (or use a link to that action). With the conventional route, adding a new action and a matching view is enough to give it a URL.
4. If you want a custom URL, add a route attribute such as `[HttpGet("about-us")]` to the action.

Use MVC tag helpers for links so the app generates the URL from the controller and action instead of hard-coding it:

```html
<a asp-controller="Livres" asp-action="Index">Catalogue complet</a>
```

To include an ID in a link, pass it as a route value:

```html
<a asp-controller="Livres" asp-action="Details" asp-route-id="1">View book</a>
```

The catalogue view already uses this pattern for each book. The navigation links are in `BiblioApp/Views/Shared/_Layout.cshtml`.

## Put reusable content inside another page

A **partial view** is a reusable piece of Razor markup that you render inside a full view. It is useful for repeating a card, a form, or another section of a page. A partial is not normally a page with its own URL; the parent view decides where it appears.

This app uses one already:

- `BiblioApp/Views/Shared/_LivreCard.cshtml` contains the markup for one book card and declares `@model BiblioApp.Models.Livre`.
- `BiblioApp/Views/Livres/Details.cshtml` includes it with `<partial name="_LivreCard" model="Model" />`.
- The `Details` action finds a book and passes it to the view with `return View(livre)`.

To add another reusable section, create a `.cshtml` partial (often named with a leading underscore), declare the model it needs, then render it from the parent view with the `<partial>` tag helper and pass the model. For example, a partial that needs one book can be rendered like this:

```razor
<partial name="_LivreCard" model="Model" />
```

For a list, render the partial inside a loop and pass the current item. The partial gets its own model value; the parent view remains responsible for the overall page and its layout.

## The shared layout

`BiblioApp/Views/_ViewStart.cshtml` selects `Views/Shared/_Layout.cshtml` as the layout for views. The layout contains the shared navigation and footer. Its `@RenderBody()` call is where each full view's content is inserted. Use a partial when you want to insert a reusable section *within* that content.

## Main folders

- `BiblioApp/Controllers/` — actions that handle requests and choose what response or view to return.
- `BiblioApp/Models/` — data classes such as `Livre`.
- `BiblioApp/Views/` — Razor views grouped by controller; `Shared/` holds layouts and partial views.
- `BiblioApp/wwwroot/` — static files such as CSS, JavaScript, and Bootstrap assets.
