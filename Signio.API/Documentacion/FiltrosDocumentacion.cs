#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Signio.API.Documentacion
{
    /// <summary>
    /// Completa cada endpoint con lo que se deduce del código: significado de los
    /// parámetros, si pide credenciales y qué puede responder. Así no hay que
    /// repetirlo a mano en cada acción.
    /// </summary>
    public class FiltroOperaciones : IOperationFilter
    {
        public void Apply(OpenApiOperation operacion, OperationFilterContext contexto)
        {
            var accion = contexto.ApiDescription.ActionDescriptor as ControllerActionDescriptor;

            DescribirParametros(operacion, accion?.ControllerName,
                conEjemplo: HttpMethods.IsGet(contexto.ApiDescription.HttpMethod ?? ""));

            // Mismo criterio que ASP.NET: [AllowAnonymous] gana sobre [Authorize].
            var metadatos = contexto.ApiDescription.ActionDescriptor.EndpointMetadata;
            bool pideCredenciales = metadatos.OfType<IAuthorizeData>().Any()
                                    && !metadatos.OfType<IAllowAnonymous>().Any();

            if (pideCredenciales)
            {
                operacion.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = DocumentacionExtensions.EsquemaBasic
                        }
                    }] = Array.Empty<string>()
                });
            }

            DescribirRespuestas(operacion, contexto.MethodInfo.ReturnType, pideCredenciales);

            if (pideCredenciales) return;
            operacion.Extensions["x-badges"] = new OpenApiArray { Etiqueta("Sin credenciales", "#b45309") };
        }

        private static void DescribirParametros(OpenApiOperation operacion, string? controlador, bool conEjemplo)
        {
            foreach (var parametro in operacion.Parameters)
            {
                var entrada = GlosarioParametros.Buscar(controlador, parametro.Name);
                if (entrada == null) continue;

                if (string.IsNullOrWhiteSpace(parametro.Description)) parametro.Description = entrada.Descripcion;

                // Solo en las consultas: el ejemplo llena el formulario de prueba, y en
                // un borrado dejaría una llamada real a un clic de distancia.
                if (conEjemplo && parametro.Example == null && entrada.Ejemplo != null)
                    parametro.Example = new OpenApiString(entrada.Ejemplo);
            }
        }

        private static void DescribirRespuestas(OpenApiOperation operacion, Type retorno, bool pideCredenciales)
        {
            var respuestas = operacion.Responses;

            // Los textos por defecto vienen en inglés ("OK", "Bad Request").
            Describir("200", DescribirExito(retorno));
            Describir("302", "Redirige a una página del portal.");
            Describir("400", "Falta un dato o no es válido. El cuerpo explica el motivo.");
            Describir("401", "No autorizado.");
            Describir("403", "Su rol no tiene acceso.");
            Describir("404", "No existe.");
            Describir("409", "Ya existe uno con ese nombre.");
            Describir("500", "Error interno.");

            if (pideCredenciales) Agregar("401", "Faltan las credenciales del API o no son válidas.");
            Agregar("500", "Error interno.");

            void Describir(string codigo, string descripcion)
            {
                if (respuestas.TryGetValue(codigo, out var respuesta)) respuesta.Description = descripcion;
            }

            void Agregar(string codigo, string descripcion)
            {
                if (!respuestas.ContainsKey(codigo)) respuestas[codigo] = new OpenApiResponse();
                respuestas[codigo].Description = descripcion;
            }
        }

        private static string DescribirExito(Type tipo)
        {
            while (tipo.IsGenericType &&
                   (tipo.GetGenericTypeDefinition() == typeof(Task<>) ||
                    tipo.GetGenericTypeDefinition() == typeof(ActionResult<>)))
            {
                tipo = tipo.GetGenericArguments()[0];
            }

            if (tipo == typeof(int)) return "Cantidad de registros afectados.";
            if (tipo == typeof(bool)) return "`true` si se completó.";
            if (tipo.IsGenericType &&
                (tipo.GetGenericTypeDefinition() == typeof(List<>) || tipo.GetGenericTypeDefinition() == typeof(IQueryable<>)))
                return "Lista de resultados. Vacía (`[]`) si no hay datos.";
            return "La llamada se procesó.";
        }

        private static OpenApiObject Etiqueta(string nombre, string color) => new()
        {
            ["name"] = new OpenApiString(nombre),
            ["color"] = new OpenApiString(color)
        };
    }

    /// <summary>
    /// Agrupa los módulos por tema y les pone un nombre legible. El nombre interno
    /// (el del controlador) no cambia, así que los enlaces siguen sirviendo.
    /// </summary>
    public class FiltroGrupos : IDocumentFilter
    {
        public void Apply(OpenApiDocument documento, DocumentFilterContext contexto)
        {
            var usados = documento.Paths.Values
                .SelectMany(ruta => ruta.Operations.Values)
                .SelectMany(operacion => operacion.Tags)
                .Select(etiqueta => etiqueta.Name)
                .ToHashSet();
            var descritos = (documento.Tags ?? new List<OpenApiTag>())
                .GroupBy(etiqueta => etiqueta.Name)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.First());

            var etiquetas = new List<OpenApiTag>();
            var grupos = new OpenApiArray();

            void AgregarGrupo(string nombre, IEnumerable<CatalogoModulos.Modulo> modulos)
            {
                var nombres = new OpenApiArray();
                foreach (var modulo in modulos.Where(m => usados.Remove(m.Controlador)))
                {
                    var etiqueta = descritos.GetValueOrDefault(modulo.Controlador)
                                   ?? new OpenApiTag { Name = modulo.Controlador };
                    etiqueta.Extensions["x-displayName"] = new OpenApiString(modulo.Nombre);
                    etiquetas.Add(etiqueta);
                    nombres.Add(new OpenApiString(modulo.Controlador));
                }
                if (nombres.Count == 0) return;
                grupos.Add(new OpenApiObject { ["name"] = new OpenApiString(nombre), ["tags"] = nombres });
            }

            foreach (var (grupo, modulos) in CatalogoModulos.Grupos) AgregarGrupo(grupo, modulos);
            AgregarGrupo(CatalogoModulos.GrupoPorDefecto,
                usados.OrderBy(n => n).Select(n => new CatalogoModulos.Modulo(n, n)).ToList());

            documento.Tags = etiquetas;
            documento.Extensions["x-tagGroups"] = grupos;
        }
    }
}
