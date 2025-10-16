using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.account;
using api.interfacess;
using api.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/account")]
    [ApiController]
    public class Accountcontroller : ControllerBase
    {
        private readonly UserManager<Appuser> _usermanger;
        private readonly Itokenservice _tokenservice;
        private readonly SignInManager<Appuser> _signinmanger;
        public Accountcontroller(UserManager<Appuser> userManager, Itokenservice a, SignInManager<Appuser> ss)
        {
            _usermanger = userManager;
            _tokenservice = a;
            _signinmanger = ss;


        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] rigsterdto regdto)
        {

            try
            {
                if (!ModelState.IsValid)
                    return BadRequest("baaaaaaaad");
                var app = new Appuser
                {
                    UserName = regdto.username,
                    Email = regdto.email,

                };
                var creatuser = await _usermanger.CreateAsync(app, regdto.password);
                if (creatuser.Succeeded)
                {
                    var roleresult = await _usermanger.AddToRoleAsync(app, "User");
                    if (roleresult.Succeeded)
                        return Ok(
                            new newuserdto
                            {
                                username = app.UserName,
                                Email = app.Email,
                                token = _tokenservice.creattoken(app)
                            }
                        );
                    else return StatusCode(500, roleresult.Errors);
                }
                return StatusCode(500, creatuser.Errors);
            }

            catch (Exception e)
            {
                return StatusCode(500, e);

            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> login(logindto log)
        {

            if (!ModelState.IsValid)
                return BadRequest("baaaaaaaad");
            var user = await _usermanger.Users.FirstOrDefaultAsync(x => x.UserName == log.Username.ToLower());
            if (user == null) return Unauthorized("invalid user name");
            var res = await _signinmanger.CheckPasswordSignInAsync(user, log.Password, false);
            if (!res.Succeeded)
                return Unauthorized("invalid password ");
            return Ok(new newuserdto
            {
                username = user.UserName,
                Email = user.Email,
                token = _tokenservice.creattoken(user)
            });

        }

    }
}