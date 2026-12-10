using Microsoft.AspNetCore.Components;
using StrongHub.Controllers;

namespace StrongHub.Web.Components;

/// <summary>
/// Base class of every page that needs a logged user.
/// If nobody is logged in, the page sends the visitor to the login page.
/// </summary>
public abstract class AuthPage : ComponentBase
{
    /// <summary>Who is logged in.</summary>
    [Inject]
    protected Session Session { get; set; }

    /// <summary>Used to move to another page.</summary>
    [Inject]
    protected NavigationManager Nav { get; set; }

    /// <summary>True when there is a logged user.</summary>
    protected bool IsLogged
    {
        get { return Session.CurrentUser != null; }
    }

    /// <summary>Runs when the page starts: sends the visitor to the login if nobody is logged in.</summary>
    protected override void OnInitialized()
    {
        if (!IsLogged)
        {
            Nav.NavigateTo("/login");
        }
    }
}
