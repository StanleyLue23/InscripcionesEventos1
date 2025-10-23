using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using InscripcionesEventos.Models;

namespace InscripcionesEventos.Controllers
{
    public class EventosController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: Eventos
        public async Task<ActionResult> Index(string buscar)
        {
            var query = db.Eventos.AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
            {
                query = query.Where(e => e.NombreEvento.Contains(buscar)
                    || e.Lugar.Contains(buscar)
                    || e.NombreInscrito.Contains(buscar));
            }

            var lista = await query.OrderBy(e => e.Fecha).ToListAsync();
            return View(lista);
        }

        // GET: Eventos/Details/5
        public async Task<ActionResult> Details(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Evento evento = await db.Eventos.FindAsync(id);
            if (evento == null) return HttpNotFound();
            return View(evento);
        }

        // GET: Eventos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Eventos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Carne,NombreEvento,Fecha,Lugar,NombreInscrito,Email")] Evento evento)
        {
            if (ModelState.IsValid)
            {
                db.Eventos.Add(evento);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(evento);
        }

        // GET: Eventos/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Evento evento = await db.Eventos.FindAsync(id);
            if (evento == null) return HttpNotFound();
            return View(evento);
        }

        // POST: Eventos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Carne,NombreEvento,Fecha,Lugar,NombreInscrito,Email")] Evento evento)
        {
            if (ModelState.IsValid)
            {
                db.Entry(evento).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(evento);
        }

        // GET: Eventos/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Evento evento = await db.Eventos.FindAsync(id);
            if (evento == null) return HttpNotFound();
            return View(evento);
        }

        // POST: Eventos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            Evento evento = await db.Eventos.FindAsync(id);
            if (evento != null)
            {
                db.Eventos.Remove(evento);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}

