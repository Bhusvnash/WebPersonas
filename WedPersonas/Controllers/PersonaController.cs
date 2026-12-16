using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WedPersonas.Models;

namespace WedPersonas.Controllers
{
		public class PersonaController : Controller
		{
				// Flujo de datos - Accion Index (GET):
				// 1. El cliente realiza una solicitud HTTP GET a /Persona o /Persona/Index (opcionalmente con el parametro "id").
				// 2. Si se proporciona un "id", el controlador solicita a la capa de datos PersonaModel.GetByIdAsync(id).
				//    - Si la persona existe, se empaqueta en una lista unitaria; si no existe, se retorna una lista vacia.
				// 3. Si no se envio "id", se solicita la lista completa mediante PersonaModel.GetAllAsync().
				// 4. El controlador envia la lista resultante como modelo hacia la vista Views/Persona/Index.cshtml para su renderizado.
				[HttpGet]
				public async Task<IActionResult> Index(long? id)
				{
						List<PersonaModel> personas;

						if (id.HasValue)
						{
								var persona = await PersonaModel.GetByIdAsync(id.Value);
								personas = persona != null ? new List<PersonaModel> { persona } : new List<PersonaModel>();
						}
						else
						{
								personas = await PersonaModel.GetAllAsync();
						}

						return View(personas);
				}

				// Flujo de datos - Accion Crear (GET):
				// 1. El cliente solicita por HTTP GET la ruta /Persona/Crear al pulsar un boton o enlace de creacion.
				// 2. El controlador genera y retorna la vista vacia Views/Persona/Crear.cshtml.
				// 3. La vista presenta el formulario HTML para que el usuario ingrese Nombre y Telefono.
				[HttpGet]
				public IActionResult Crear()
				{
						return View();
				}

				// Flujo de datos - Accion Crear (POST):
				// 1. El usuario completa el formulario y envia una peticion HTTP POST con los campos Nombre y Telefono.
				// 2. El mecanismo de Model Binding de ASP.NET Core recolecta los valores del formulario y construye el objeto PersonaModel.
				// 3. El controlador valida que el objeto recibido sea valido.
				// 4. Se invoca de manera asincrona PersonaModel.NewPersonaAsync(persona) para persistir el nuevo registro en la base de datos SQL.
				// 5. Tras completar la insercion, se emite una redireccion HTTP 302 hacia la accion Index para refrescar el listado.
				[HttpPost]
				public async Task<IActionResult> Crear(PersonaModel persona)
				{
						if (ModelState.IsValid)
						{
								await PersonaModel.NewPersonaAsync(persona);
								return RedirectToAction("Index");
						}

						return View(persona);
				}

				// Flujo de datos - Accion Editar (GET):
				// 1. El usuario hace clic en el enlace "Editar" de un registro, enviando una peticion HTTP GET con el parametro "id".
				// 2. El controlador recibe el "id" y consulta la base de datos mediante PersonaModel.GetByIdAsync(id).
				// 3. Si no se encuentra un registro con ese ID, redirige al listado principal Index.
				// 4. Si el registro existe, el objeto PersonaModel se pasa a la vista Views/Persona/Editar.cshtml para precargar sus campos en el formulario.
				[HttpGet]
				public async Task<IActionResult> Editar(long id)
				{
						var persona = await PersonaModel.GetByIdAsync(id);
						if (persona == null)
						{
								return RedirectToAction("Index");
						}

						return View(persona);
				}

				// Flujo de datos - Accion Editar (POST):
				// 1. El usuario modifica los datos en el formulario de edicion y envia la peticion HTTP POST.
				// 2. El Model Binding mapea el campo oculto Id, junto con Nombre y Telefono, dentro de la instancia PersonaModel.
				// 3. El controlador verifica la validez del modelo e invoca PersonaModel.UpdateAsync(persona) para actualizar el registro en la base de datos.
				// 4. Se redirige al cliente a la accion Index para visualizar la lista actualizada.
				[HttpPost]
				public async Task<IActionResult> Editar(PersonaModel persona)
				{
						if (ModelState.IsValid)
						{
								await PersonaModel.UpdateAsync(persona);
								return RedirectToAction("Index");
						}

						return View(persona);
				}

				// Flujo de datos - Accion Delete (POST):
				// 1. El usuario envia el formulario de eliminacion asociado a un registro especifico, suministrando el parametro "id".
				// 2. El controlador valida el token anti-CSRF e invoca de forma asincrona PersonaModel.DeleteAsync(id).
				// 3. Si no se elimino ninguna fila (el id no existe), responde con NotFound() (HTTP 404).
				// 4. Si se elimino el registro, redirige a la accion Index mostrando la lista actualizada.
				[HttpPost]
				[ValidateAntiForgeryToken]
				public async Task<IActionResult> Delete(long id)
				{
						var eliminado = await PersonaModel.DeleteAsync(id);
						if (!eliminado)
						{
								return NotFound();
						}

						return RedirectToAction("Index");
				}
		}
}
