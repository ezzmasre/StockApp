using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.conntent;
using api.interfacess;
using api.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class commentcontrollers : ControllerBase
    {
        private readonly icommentrepistery _commentrepo;
        private readonly IStockrepostery _stuckrepo;

        public commentcontrollers(icommentrepistery cpm, IStockrepostery s)

        {
            _commentrepo = cpm;
            _stuckrepo = s;

        }
        [HttpGet]
        public async Task<IActionResult> getall()
        {
            var comment = await _commentrepo.getalllasnc();
            var commentdto = comment.Select(s => s.tocommentdto());
            return Ok(commentdto);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> getbyid([FromRoute] int id)
        {
            var coment = await _commentrepo.getbyid(id);

            if (coment == null)
            {
                return NotFound();
            }
            return Ok(coment.tocommentdto());
        }
        [HttpPost("{stoukid}")]
        public async Task<IActionResult> creat([FromRoute] int stoukid, creatcommentdto commentdto)
        {
            if (!await _stuckrepo.stockexixt(stoukid))
            {
                return BadRequest("id not exixt");
            }
            else
            {
                var comentmodel = commentdto.tocreatcoment(stoukid);
                await _commentrepo.creatasnc(comentmodel);
                return CreatedAtAction(nameof(getbyid), new { id = comentmodel }, comentmodel.tocommentdto());

            }

        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> update([FromRoute] int id, [FromBody] creatcommentdto creat)
        {

            var comment = await _commentrepo.update(id, creat.toupdate());
            if (comment == null)
            {
                return BadRequest("u have bad request");

            }
            return Ok(comment);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> deleate([FromRoute] int id)
        {
            var ezz = await _commentrepo.deleat(id);
            if (ezz == null)
                return BadRequest("no id same u send");
            return Ok("delete succsefull");
        }

    }
}