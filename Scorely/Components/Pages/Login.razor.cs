using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MudBlazor;
using Scorely.Models;

namespace Scorely.Components.Pages;

public partial class Login
{
    private readonly LoginModel loginModel = new();
    private bool isLoading = false;

    [Inject]
    public required UserManager<User> UserManager { get; set; }

    [Inject]
    public required SignInManager<User> SignInManager { get; set; }

    [Inject]
    public required NavigationManager Navigation { get; set; }

    [Inject]
    public required ISnackbar Snackbar { get; set; }

    private async Task HandleLogin()
    {
        isLoading = true;

        var result = await SignInManager.PasswordSignInAsync(
            loginModel.Email,
            loginModel.Password,
            loginModel.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            Snackbar.Add("Welcome back!", Severity.Success);
            Navigation.NavigateTo("/");
        }
        else
        {
            Snackbar.Add("Invalid email or password", Severity.Error);
        }

        isLoading = false;
    }
}
