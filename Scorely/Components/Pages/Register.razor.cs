using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using MudBlazor;
using Scorely.Models;

namespace Scorely.Components.Pages;

public partial class Register
{
    private readonly RegisterModel registerModel = new();
    private bool isLoading = false;

    [Inject]
    public required UserManager<User> UserManager { get; set; }

    [Inject]
    public required SignInManager<User> SignInManager {  get; set; }

    [Inject]
    public required NavigationManager Navigation { get; set; }

    [Inject]
    public required ISnackbar Snackbar { get; set; }

    private async Task HandleRegister()
    {
        isLoading = true;

        var user = new User
        {
            UserName = registerModel.Email,
            Email = registerModel.Email,
            DisplayName = registerModel.DisplayName,
            CreatedAt = DateTime.UtcNow
        };

        var result = await UserManager.CreateAsync(user, registerModel.Password);

        if (result.Succeeded)
        {
            await SignInManager.SignInAsync(user, isPersistent: false);
            Snackbar.Add($"Welcome to Scorely, {user.DisplayName}!", Severity.Success);
            Navigation.NavigateTo("/");
        }
        else
        {
            foreach (var error in result.Errors)
            {
                Snackbar.Add(error.Description, Severity.Error);
            }
        }

        isLoading = false;
    }
}
