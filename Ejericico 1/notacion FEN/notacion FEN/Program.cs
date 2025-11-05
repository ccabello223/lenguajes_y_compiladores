using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese cadena Fen");
        string c = Console.ReadLine()!;
        if (isFen(c))
        {
            Console.WriteLine("Es notacion Fen");
        }
        else { 
            Console.WriteLine("No es notacion Fen");
        }
    }

    static bool isFen(string c)
    {
        string[] partes = c.Trim().Split(' ');

        if (partes.Length != 6)
        {
            return false;
        }

        string posicion = partes[0];
        string turno = partes[1];
        string enroques = partes[2];
        string paso = partes[3];
        string semimovs = partes[4];
        string jugada = partes[5];

        if (!validarPosiciones(posicion))
            return false;
  

        if (turno != "w" && turno != "b")
            return false;

        if (enroques != "-" && !enroques.All(c => "KQkq".Contains(c)))
            return false;
        

        if (paso != "-" && !System.Text.RegularExpressions.Regex.IsMatch(paso, "^[a-h][36]$"))
            return false;
        

        if (!int.TryParse(semimovs, out int s) || s < 0) 
            return false;
        

        if (!int.TryParse(jugada, out int j) || j < 1)
           return false;
        

        return true;
    }

    static bool validarPosiciones(string posicion)
    {
        string[] filas = posicion.Split('/');

        if (filas.Length != 8)
            return false;

        foreach (string fila in filas)
        {
            int conteoC = 0;

            foreach (char c in fila)
            {
                if (char.IsDigit(c))
                {
                    int vacias = c - '0';
                    conteoC += vacias;
                }else if ("rnbqkpRNBQKP".Contains(c)){
                    conteoC++;
                }
                else
                {   
                    //caracter invalido
                    return false;
                }
            }

            if (conteoC != 8)
                return false;
        }
        return true;
    }




}
