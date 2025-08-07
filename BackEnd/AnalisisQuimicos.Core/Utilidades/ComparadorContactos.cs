using AnalisisQuimicos.Core.Entities;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AnalisisQuimicos.Core.Utilidades
{
    public class ComparadorContactos
    {
        public static bool CompararContactos(ClientesContactos contacto1, ClientesContactos contacto2)
        {
            PropertyInfo[] propiedades = typeof(ClientesContactos).GetProperties();

            foreach (PropertyInfo prop in propiedades)
            {
                object dataFromCompare = contacto1.GetType().GetProperty(prop.Name).GetValue(contacto1, null);

                object dataToCompare = contacto2.GetType().GetProperty(prop.Name).GetValue(contacto2, null);
                if (dataFromCompare != null && dataToCompare != null)
                {
                    if (dataFromCompare.ToString() != dataToCompare.ToString())
                    {
                        return false;
                    }
                }
                if (dataFromCompare != null && dataToCompare == null)
                {
                    return false;
                }
                if (dataToCompare != null && dataFromCompare == null)
                {
                    return false;
                }

            }
            return true;
        }

        public static void ModificarContactoViejo(ref ClientesContactos contactoViejo, ClientesContactos contactoModificado)
        {
            try
            {
                contactoViejo.IdCliente = contactoModificado.IdCliente;
                contactoViejo.Nombre = contactoModificado.Nombre;
                contactoViejo.Extension = contactoModificado.Extension;
                contactoViejo.Telefono1 = contactoModificado.Telefono1;
                contactoViejo.Direccion = contactoModificado.Direccion;
                contactoViejo.Cargo = contactoModificado.Cargo;
                contactoViejo.Email = contactoModificado.Email;
                contactoViejo.Comentarios = contactoModificado.Comentarios;
                contactoViejo.ContactoPrincipal = contactoModificado.ContactoPrincipal;
            }
            catch (Exception ex)
            {

            }

        }

        public static ClientesContactosHistorico CrearContactoHistorico(ClientesContactos contactoModificado)
        {
            ClientesContactosHistorico clienteHistorico = new ClientesContactosHistorico();
            clienteHistorico.IdCliente = contactoModificado.IdCliente;
            clienteHistorico.Nombre = contactoModificado.Nombre;
            clienteHistorico.Extension = contactoModificado.Extension;
            clienteHistorico.Telefono1 = contactoModificado.Telefono1;
            clienteHistorico.Direccion = contactoModificado.Direccion;
            clienteHistorico.Cargo = contactoModificado.Cargo;
            clienteHistorico.Email = contactoModificado.Email;
            clienteHistorico.ContactoPrincipal = contactoModificado.ContactoPrincipal;
            clienteHistorico.FechaAltaRegistro = contactoModificado.FechaAltaRegistro;
            return clienteHistorico;
        }
    }
}
