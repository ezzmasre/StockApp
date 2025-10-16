using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Extensions;
using api.interfacess;
using api.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/portfolio")]
    public class Appuserstockcontrollers : ControllerBase
    {
        private readonly UserManager<Appuser> _userManager;
        private readonly IStockrepostery _stockrepos;
        private readonly ipprofiles _pprofiles;

        public Appuserstockcontrollers(UserManager<Appuser> userManager, IStockrepostery stockreposte, ipprofiles s)
        {
            _stockrepos = stockreposte;
            _userManager = userManager;
            _pprofiles = s;

        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> getprofileuser()

        {

            var username = User.getusername();
            var appuser = await _userManager.FindByNameAsync(username);
            var userpro = await _pprofiles.getuserprofilestocks(appuser);
            return Ok(userpro);


        }

    }
}