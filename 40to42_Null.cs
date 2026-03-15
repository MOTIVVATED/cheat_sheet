using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 01.02.2026 / день 2

//урок 40 оператор объединения с null – ??

namespace cheat_sheet
{
  internal class Lessons_40_to_42_Null
	{
    public static void Main()
    {
			//урок 40 оператор объединения с null – ??

			string str40 = null;
      string result = str40 ?? "no data";
      Console.WriteLine(result);

			//урок 41 оператор присваивания объединения со значением null – ??=

			string str41 = null;
			str40 ??= "no data";
			Console.WriteLine(str40);


			//урок 42 оператор условного null – ?.
			//Person person = new Person();
			//Console.WriteLine(person?.Contacts?.PhoneNumber ?? "no data");
			//оператор останавливает выполнение,
			//если значение слева от оператора равно null,
			//и возвращает null вместо выбрасывания исключения

		}
	}


}
