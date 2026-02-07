using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Data;
using Models;

namespace Controllers
{
    public class producController : ApiController
    {
        public List<produc> Get()
        {
            Console.WriteLine("mensaje");
            return producData.Listar();
        }

        public produc Get(int id)
        {
            return producData.Obtener(id);
        }

        public bool Post([FromBody]produc oproduc)
        {
            return producData.Registrar(oproduc);
        }

        public bool Put([FromBody]produc oproduc)
        {
            return producData.Modificar(oproduc);
        }

        public bool Delete(int id)
        {
            return producData.Eliminar(id);
        }
    }
}