using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using api.interfacess;
using api.models;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;

namespace api.Service
{
    public class tokenservice : Itokenservice
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;
        public tokenservice(IConfiguration congig)
        {
            _config = congig;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:SigningKey"]));

        }
        public string creattoken(Appuser a)
        {
            var claim = new List<Claim>{
            new Claim (JwtRegisteredClaimNames.Email,a.Email),
        new Claim (JwtRegisteredClaimNames.GivenName,a.UserName)
            };
            var CARDS = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);
            var tokendec = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claim),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = CARDS,
                Issuer = _config["JWT:Issuer"],
                Audience = _config["JWT:Audience"]
            };
            var tokenhandler = new JwtSecurityTokenHandler();
            var token = tokenhandler.CreateToken(tokendec);
            return tokenhandler.WriteToken(token);
        }
    }
}