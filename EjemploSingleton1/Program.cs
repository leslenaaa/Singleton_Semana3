using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploSingleton1
{
	public class SingletonExample1
	{

		private static SingletonExample1? instancia;
		public string nombre = "Juana Aguilar";

		public Guid Id { get; set; }

		// Crear un constructor
		// Que debe ser privado para evitar que se instancie
		// desde afuera de la clase.
		private SingletonExample1()
		{
			Id = Guid.NewGuid();
		}

		// Se crea un metodo con el cual se va a verificar si ya existe una instancia de la clase.
		public static SingletonExample1 getisntance()
		{
			if (instancia == null)
			{
				instancia = new SingletonExample1();
			}
			return instancia;
		}
	}
}


