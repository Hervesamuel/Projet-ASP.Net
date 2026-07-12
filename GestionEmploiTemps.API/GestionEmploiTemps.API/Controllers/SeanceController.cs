using GestionEmploiTemps.API.Data;
using GestionEmploiTemps.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SeanceController(AppDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var seances =
                    await _context.Seances

                    .Include(s => s.Parcours)
                    .Include(s => s.Matiere)
                    .Include(s => s.Enseignant)
                    .Include(s => s.Salle)
                    .Include(s => s.Creneau)

                    .ToListAsync();

                return Ok(seances);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    ex.Message
                );
            }
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Create(
            Seance s)
        {
            try
            {
                //  collision salle
                var conflitSalle = await _context.Seances
                    .Include(x => x.Creneau)
                    .Include(x => x.Matiere)
                    .Include(x => x.Enseignant)
                    .FirstOrDefaultAsync(x =>
                        x.IdSalle == s.IdSalle &&
                        x.IdCreneau == s.IdCreneau
                    );

                if (conflitSalle != null)
                {
                    return BadRequest(
                        $"Cette salle n'est plus disponible " +
                        $"({conflitSalle.Matiere?.Nom} avec " +
                        $"{conflitSalle.Enseignant?.Prenom} {conflitSalle.Enseignant?.Nom}) " +
                        $"jusqu'à {conflitSalle.Creneau?.HeureFin:hh\\:mm} " +
                        $"le {conflitSalle.Creneau?.Jour}."
                    );
                }

                // collision enseignant
                var conflitEnseignant = await _context.Seances
                    .Include(x => x.Creneau)
                    .Include(x => x.Matiere)
                    .Include(x => x.Salle)
                    .FirstOrDefaultAsync(x =>
                        x.IdEns == s.IdEns &&
                        x.IdCreneau == s.IdCreneau
                    );

                if (conflitEnseignant != null)
                {
                    return BadRequest(
                        $"Cet enseignant n'est plus disponible " +
                        $"({conflitEnseignant.Matiere?.Nom} en salle " +
                        $"{conflitEnseignant.Salle?.Nom}) " +
                        $"jusqu'à {conflitEnseignant.Creneau?.HeureFin:hh\\:mm} " +
                        $"le {conflitEnseignant.Creneau?.Jour}."
                    );
                }

                // collision parcours
                bool parcoursOccupe =
                    await _context.Seances.AnyAsync(x =>
                        x.IdParcours == s.IdParcours &&
                        x.IdCreneau == s.IdCreneau
                    );

                if (parcoursOccupe)
                {
                    return BadRequest(
                        "Ce parcours a déjà une séance sur ce créneau."
                    );
                }
                await _context.Seances.AddAsync(s);

                await _context.SaveChangesAsync();

                return Ok(
                    "Séance ajoutée"
                );
            }
            catch (Exception ex)
            {
                var message = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, message);
            }
        }

        //GETBYID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var seance = await _context.Seances
                    .Include(s => s.Parcours)
                    .Include(s => s.Matiere)
                    .Include(s => s.Enseignant)
                    .Include(s => s.Salle)
                    .Include(s => s.Creneau)
                    .FirstOrDefaultAsync(s => s.IdSeance == id);

                if (seance == null)
                    return NotFound("Séance introuvable");

                return Ok(seance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            
            }
        }
        //EDIT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Seance s)
        {
            try
            {
                if (id != s.IdSeance)
                    return BadRequest("ID invalide");
                // collisions 
                var conflitSalle = await _context.Seances
                    .Include(x => x.Creneau)
                    .Include(x => x.Matiere)
                    .Include(x => x.Enseignant)
                    .FirstOrDefaultAsync(x =>
                        x.IdSeance != id &&
                        x.IdSalle == s.IdSalle &&
                        x.IdCreneau == s.IdCreneau
                    );

                if (conflitSalle != null)
                    return BadRequest(
                        $"Cette salle n'est plus disponible " +
                        $"({conflitSalle.Matiere?.Nom} avec " +
                        $"{conflitSalle.Enseignant?.Prenom} {conflitSalle.Enseignant?.Nom}) " +
                        $"jusqu'à {conflitSalle.Creneau?.HeureFin:hh\\:mm} " +
                        $"le {conflitSalle.Creneau?.Jour}."
                    );

                var conflitEnseignant = await _context.Seances
                    .Include(x => x.Creneau)
                    .Include(x => x.Matiere)
                    .Include(x => x.Salle)
                    .FirstOrDefaultAsync(x =>
                        x.IdSeance != id &&
                        x.IdEns == s.IdEns &&
                        x.IdCreneau == s.IdCreneau
                    );

                if (conflitEnseignant != null)
                    return BadRequest(
                        $"Cet enseignant n'est plus disponible " +
                        $"({conflitEnseignant.Matiere?.Nom} en salle " +
                        $"{conflitEnseignant.Salle?.Nom}) " +
                        $"jusqu'à {conflitEnseignant.Creneau?.HeureFin:hh\\:mm} " +
                        $"le {conflitEnseignant.Creneau?.Jour}."
                    );

                bool parcoursOccupe =
                    await _context.Seances.AnyAsync(x =>
                        x.IdSeance != id &&
                        x.IdParcours == s.IdParcours &&
                        x.IdCreneau == s.IdCreneau
                    );

                if (parcoursOccupe)
                    return BadRequest("Ce parcours a déjà une séance sur ce créneau.");

                _context.Entry(s).State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return Ok("Séance modifiée");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id)
        {
            try
            {
                var seance =
                    await _context.Seances
                    .FindAsync(id);

                if (seance == null)
                {
                    return NotFound(
                        "Séance introuvable"
                    );
                }

                _context.Seances.Remove(seance);

                await _context.SaveChangesAsync();

                return Ok(
                    "Supprimée"
                );
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    ex.Message
                );
            }
        }
    }
}