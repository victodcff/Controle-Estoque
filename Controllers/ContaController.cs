using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;
using PainelBotecos.ViewModels;

namespace PainelBotecos.Controllers;

public class ContaController : BaseController
{
    private readonly SignInManager<ApplicationUser> _sign;
    private readonly UserManager<ApplicationUser> _users;

    public ContaController(AppDbContext db, SignInManager<ApplicationUser> sign, UserManager<ApplicationUser> users)
        : base(db)
    {
        _sign = sign;
        _users = users;
    }

    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Estoque");
        await CarregarBares();
        return View(new LoginVM { ReturnUrl = returnUrl });
    }

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid) { await CarregarBares(); return View(vm); }

        var res = await _sign.PasswordSignInAsync(vm.Email.Trim(), vm.Senha, vm.Lembrar, lockoutOnFailure: true);
        if (res.Succeeded)
        {
            // Depois de entrar, a pessoa escolhe o bar (a escolha anterior é apagada no logout).
            if (!Request.Cookies.ContainsKey(CookieBar))
                return RedirectToAction("Escolher", "Bar");
            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return LocalRedirect(vm.ReturnUrl);
            return RedirectToAction("Index", "Estoque");
        }

        ModelState.AddModelError("", res.IsLockedOut
            ? "Muitas tentativas. Aguarde alguns minutos e tente de novo."
            : "E-mail ou senha incorretos.");
        vm.Senha = "";
        await CarregarBares();
        return View(vm);
    }

    private async Task CarregarBares() =>
        ViewBag.Restaurantes = await Db.Restaurantes.AsNoTracking().OrderBy(r => r.Id).ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _sign.SignOutAsync();
        Response.Cookies.Delete(CookieBar);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public async Task<IActionResult> Perfil()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return RedirectToAction(nameof(Login));
        return View(new PerfilVM { Nome = user.Nome, Email = user.Email ?? "" });
    }

    [HttpPost]
    public async Task<IActionResult> Perfil(PerfilVM vm)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return RedirectToAction(nameof(Login));
        vm.Email = user.Email ?? "";
        if (!ModelState.IsValid) return View(vm);

        user.Nome = vm.Nome.Trim();
        var res = await _users.UpdateAsync(user);
        if (!res.Succeeded)
        {
            foreach (var e in res.Errors) ModelState.AddModelError("", e.Description);
            return View(vm);
        }

        await _sign.RefreshSignInAsync(user);   // atualiza o nome mostrado no menu
        TempData["ok"] = "Nome atualizado.";
        return RedirectToAction(nameof(Perfil));
    }

    [HttpGet]
    public IActionResult AlterarSenha() => View(new AlterarSenhaVM());

    [HttpPost]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _users.GetUserAsync(User);
        if (user == null) return RedirectToAction(nameof(Login));

        var res = await _users.ChangePasswordAsync(user, vm.SenhaAtual, vm.NovaSenha);
        if (!res.Succeeded)
        {
            foreach (var e in res.Errors) ModelState.AddModelError("", e.Description);
            return View(vm);
        }

        await _sign.RefreshSignInAsync(user);
        TempData["ok"] = "Senha alterada com sucesso.";
        return RedirectToAction("Index", "Estoque");
    }

    [AllowAnonymous]
    public IActionResult AcessoNegado() => View();
}
