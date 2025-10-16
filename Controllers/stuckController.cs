using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.data;
using api.Dtos.stouk;
using api.interfacess;
using api.Mappers;
using api.repostery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace api.controlles
{
    [Route("api/stock")]
    [ApiController]
    public class stuckController : ControllerBase
    {
        private readonly Applectiondbcontext _context;

        private readonly IStockrepostery _stockrepo;
        public stuckController(Applectiondbcontext context, IStockrepostery stockrepo)
        {
            _context = context;
            _stockrepo = stockrepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string name = null, [FromQuery] string symbol = null)
        {
            var stocks = await _stockrepo.getalllasnc();
            if (!string.IsNullOrEmpty(symbol))
            {
                stocks = await _stockrepo.getalllbyquare(symbol, name);
            }

            if (!string.IsNullOrEmpty(name))
            {
                stocks = await _stockrepo.getalllbyquare(symbol, name);
            }

            var stukdto = stocks.Select(s => s.tostocktdo());
            return Ok(stukdto);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> getbyid([FromRoute] int id)
        {
            var stouck = await _stockrepo.getbyidasync(id);
            if (stouck == null)
            {
                return NotFound();
            }

            return Ok(stouck.tostocktdo());
        }
        [HttpPost]
        public async Task<IActionResult> creat([FromBody] creatstockrequestdto stockdto)
        {
            var stockmodel = stockdto.tostockfromrequestdto();
            await _stockrepo.creatasync(stockmodel);
            return CreatedAtAction(nameof(getbyid), new { id = stockmodel.id }, stockmodel);

        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> update([FromRoute] int id, [FromBody] updatestuckrequestdto updatest)
        {
            var stouckmodel = await _stockrepo.updateasync(id, updatest);
            if (stouckmodel == null)
                return NotFound();


            return Ok(stouckmodel.tostocktdo());

        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> deleate([FromRoute] int id)
        {
            var stouckmodel = await _stockrepo.deleateasync(id);
            if (stouckmodel == null)
                return NotFound();

            return NoContent();
        }
        [HttpGet("filter")]
        public async Task<IActionResult> GetByQuery([FromQuery] string name, [FromQuery] string symbol)
        {
            var stouckmodel = await _stockrepo.getalllbyquare(symbol, name);
            return Ok(stouckmodel);
        }
    }
}