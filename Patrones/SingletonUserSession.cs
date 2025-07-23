using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Patrones
{
    internal class SingletonUserSession
    {
        private static SingletonUserSession instance = null;
        private static readonly object padlock = new object();

        private Usuario currentUser;

        private SingletonUserSession()
        {
            // Inicializar usuario actual a null
            currentUser = null;
        }

        public static SingletonUserSession Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new SingletonUserSession();
                    }
                    return instance;
                }
            }
        }

        public Usuario CurrentUser
        {
            get { return currentUser; }
            set { currentUser = value; }
        }

        public bool IsLoggedIn
        {
            get { return currentUser != null; }
        }

        public void Login(Usuario usuario)
        {
            currentUser = usuario;
        }

        public void Logout()
        {
            currentUser = null;
        }
    }
}
