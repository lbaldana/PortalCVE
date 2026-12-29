using DataEntry.Client.Application.Options;
using DataEntry.Client.Domain.ValueObjects;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Services
{
    public class DocumentoService
    {
        private readonly FeatureOptions _features;

        public DocumentoService(IOptions<FeatureOptions> options)
        {
            _features = options.Value;
        }

        public bool ValidarCnpj(string cnpj)
        {
            return Cnpj.EhValido(cnpj, _features.PermitirCnpjAlfanumerico);
        }
    }
}
