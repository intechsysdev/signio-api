using RestSharp;
using SignioWS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SignioWS.Helpers
{
	/// <summary>
	/// Helper class for generating random values
	/// </summary>
	public static class RandomHelper
	{
		private static Random randomSeed = new Random();
		/// <summary>
		/// Returns a random number.
		/// </summary>
		/// <param name="min">Minimal result</param>
		/// <param name="max">Maximal result</param>
		/// <returns>Random number</returns>
		public static int RandomNumber(int Minimal, int Maximal)
		{
			int rand;
			Random random = new Random();
			rand = random.Next(Minimal, Maximal);
			return rand;
		}
	}
}
