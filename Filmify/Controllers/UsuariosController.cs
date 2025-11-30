using Filmify.Models;
using Filmify.Servicios;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;
using System.Security.Claims;

namespace Filmify.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IRepositorioUsuarios repositorioUsuarios;
        private readonly IRepositorioFavoritos repositorioFavoritos;
        private readonly IRepositorioResenas repositorioResenas;

        public UsuariosController(IRepositorioUsuarios repositorioUsuarios, IRepositorioFavoritos repositorioFavoritos,
            IRepositorioResenas repositorioResenas)
        {
            this.repositorioUsuarios = repositorioUsuarios;
            this.repositorioFavoritos = repositorioFavoritos;
            this.repositorioResenas = repositorioResenas;
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var yaExisteUsuario = await repositorioUsuarios.Existe(model.Email);

            if (yaExisteUsuario)
            {
                ModelState.AddModelError(nameof(model.Email), $"El email: {model.Email} ya fue registrado");
                return View(model);
            }

            var nuevoUsuario = new Usuario
            {
                Nombre = model.Nombre,
                Email = model.Email,
                Bio = model.Bio,
            };

            try
            {
                await repositorioUsuarios.Crear(nuevoUsuario, model.Password);
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al registrar el usuario.");
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)
                return View(loginViewModel);

            var usuario = await repositorioUsuarios.ValidarUsuario(loginViewModel.Email, loginViewModel.Password);

            if (usuario != null) 
            {
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, usuario.Email),
            new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
            new Claim("NombreCompleto", usuario.Nombre),
            new Claim("FotoPerfil", usuario.PerfilURL)
        };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos");
                return View(loginViewModel);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public async Task<IActionResult> Editar()
        {

            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para añadir reseñas.";
                return RedirectToAction("Login", "Usuarios");
            }
            int usuarioId = int.Parse(usuarioIdString);

            var usuario = await repositorioUsuarios.ObtenerPorId(usuarioId);

            if (usuario == null)
                return RedirectToAction("Login");

            var peliculas = await repositorioFavoritos.ObtenerPelisFavs(usuarioId);
            var series = await repositorioFavoritos.ObtenerSeriesFavs(usuarioId);

            var peliculasSelect = peliculas
                .Select(p => new SelectListItem { Value = p.MedioId.ToString(), Text = p.Titulo })
                .ToList();
            var seriesSelect = series
                .Select(s => new SelectListItem { Value = s.MedioId.ToString(), Text = s.Titulo })
                .ToList();

            var modelo = new PerfilUsuarioViewModel
            {
                Nombre = usuario.Nombre,
                Bio = usuario.Bio,
                PeliculasFavoritas = peliculasSelect,
                SeriesFavoritas = seriesSelect,
                PeliculaMedioId = usuario.PeliculaMedioId,
                SerieMedioId = usuario.SerieMedioId,
                PerfilURL = usuario.PerfilURL,
                PortadaURL = usuario.PortadaURL
            };

            return View(modelo);
        }


        [HttpPost]
        public async Task<IActionResult> Editar(PerfilUsuarioViewModel modelo, string returnUrl = null)
        {

            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para añadir reseñas.";
                return RedirectToAction("Login", "Usuarios");
            }
            int usuarioId = int.Parse(usuarioIdString);

            await repositorioUsuarios.Actualizar(usuarioId, modelo.Nombre, modelo.Bio, modelo.PerfilURL, modelo.PortadaURL);

            await repositorioUsuarios.ActualizarPeliDestacada(usuarioId, modelo.PeliculaMedioId);
            await repositorioUsuarios.ActualizarSerieDestacada(usuarioId, modelo.SerieMedioId);


            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            TempData["MensajeConfirmacion"] = "Tu perfil fue actualizado";
            return RedirectToAction("Editar");
        }


        public async Task<IActionResult> Perfil()
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para ver tu perfil.";
                return RedirectToAction("Login", "Usuarios");
            }

            int usuarioId = int.Parse(usuarioIdString);

            var usuario = await repositorioUsuarios.ObtenerPorId(usuarioId);

            if (usuario == null) { return NotFound(); };

            var resenasDb = await repositorioResenas.ObtenerResenasPorUsuarioId(usuarioId);

            var resenasViewModel = resenasDb.Select(r => new ResenaViewModel
            {
                ResenaId = r.ResenaId,
                Calificacion = r.Calificacion,
                Texto = r.Texto,
                FechaCreacion = r.FechaCreacion,

                TituloMedio = r.TituloMedio,
                MedioId = r.MedioId,

                UsuarioId = usuario.UsuarioId,
                Nombre = usuario.Nombre,
                PerfilURL = usuario.PerfilURL,

                Comentarios = new List<Comentario>()

            }).ToList();

            var modelo = new PerfilUsuarioViewModel
            {
                Nombre = usuario.Nombre,
                Bio = usuario.Bio,
                PeliculaMedioId = usuario.PeliculaMedioId,
                SerieMedioId = usuario.SerieMedioId,
                PerfilURL = usuario.PerfilURL,
                PortadaURL = usuario.PortadaURL,

                Resenas = resenasViewModel,

            };
            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> PerfilPublico(int usuarioId)
        {
            var usuario = await repositorioUsuarios.ObtenerPorId(usuarioId);
            
            if(usuario == null) { return NotFound(); }

            var resenasDb = await repositorioResenas.ObtenerResenasPorUsuarioId(usuarioId);

            var resenasViewModel = resenasDb.Select(r => new ResenaViewModel
            {
                ResenaId = r.ResenaId,
                Calificacion = r.Calificacion,
                Texto = r.Texto,
                FechaCreacion = r.FechaCreacion,

                TituloMedio = r.TituloMedio,
                MedioId = r.MedioId,

                UsuarioId = usuario.UsuarioId,
                Nombre = usuario.Nombre,
                PerfilURL = usuario.PerfilURL,

                Comentarios = new List<Comentario>()

            }).ToList();

            var modelo = new PerfilUsuarioViewModel
            {
                Nombre = usuario.Nombre,
                Bio = usuario.Bio,
                PeliculaMedioId = usuario.PeliculaMedioId,
                SerieMedioId = usuario.SerieMedioId,
                PerfilURL = usuario.PerfilURL,
                PortadaURL = usuario.PortadaURL,

                Resenas = resenasViewModel
            };

            return View(modelo);
        }

    }
}
