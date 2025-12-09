using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;


enum Estado : byte { Susceptible = 0, Infectado = 1, Recuperado = 2, Muerto = 3 }

class SimuSIR
{
    const int N = 1000; 
    const int DIAS = 365;
    const int EXPORTAR_CADA_X_DIAS = 5; 
    
    const double PROB_CONTAGIO = 0.25;
    const double PROB_RECUPERACION = 0.10;
    const double PROB_MUERTE = 0.01;

    static void Main(string[] args)
    {
        Console.WriteLine($"--- SIR Model {N}x{N} ---");
        
        if (!Directory.Exists("output_frames")) Directory.CreateDirectory("output_frames");

        
        Console.WriteLine("Ejecutando Secuencial...");
        long tSec = EjecutarSimulacion(paralelo: false, hilos: 1, guardarFrames: false);
        Console.WriteLine($"[Secuencial] Tiempo: {tSec} ms");

        int[] cores = { 1, 2, 4, 8 };
        Console.WriteLine("\nIniciando Scaling Paralelo...");
        Console.WriteLine("Cores\tTiempo(ms)\tSpeedUp");
        
        foreach (var c in cores)
        {
            bool generarVisual = (c == 4); 
            long tPar = EjecutarSimulacion(paralelo: true, hilos: c, guardarFrames: generarVisual);
            
            double speedup = (double)tSec / tPar;
            Console.WriteLine($"{c}\t{tPar}\t\t{speedup:F2}x");
        }
        
        Console.WriteLine("\nListo. Ejecuta el script de Python para generar el video.");
    }

    static long EjecutarSimulacion(bool paralelo, int hilos, bool guardarFrames)
    {
        Estado[,] gridLectura = new Estado[N, N];
        Estado[,] gridEscritura = new Estado[N, N];
        
        for(int i=0; i<N; i++)
            for(int j=0; j<N; j++) 
                gridLectura[i,j] = Estado.Susceptible;

        gridLectura[N/2, N/2] = Estado.Infectado;
        gridLectura[N/4, N/4] = Estado.Infectado; 

        GC.Collect(); 
        Stopwatch sw = Stopwatch.StartNew();

        for (int dia = 0; dia < DIAS; dia++)
        {
            if (paralelo)
            {
                Parallel.For(0, N, new ParallelOptions { MaxDegreeOfParallelism = hilos }, row =>
                {
                    Random localRnd = new Random(row * dia + hilos); 
                    for (int col = 0; col < N; col++)
                        ActualizarCelda(gridLectura, gridEscritura, row, col, localRnd);
                });
            }
            else
            {
                Random rnd = new Random(dia);
                for (int row = 0; row < N; row++)
                    for (int col = 0; col < N; col++)
                        ActualizarCelda(gridLectura, gridEscritura, row, col, rnd);
            }

            if (guardarFrames && dia % EXPORTAR_CADA_X_DIAS == 0)
            {
                ExportarBinario(gridEscritura, dia);
            }

            var temp = gridLectura;
            gridLectura = gridEscritura;
            gridEscritura = temp;
        }

        sw.Stop();
        return sw.ElapsedMilliseconds;
    }

    static void ActualizarCelda(Estado[,] oldGrid, Estado[,] newGrid, int r, int c, Random rnd)
    {
        Estado estado = oldGrid[r, c];
        
        if (estado == Estado.Infectado)
        {
            double p = rnd.NextDouble();
            if (p < PROB_MUERTE) newGrid[r, c] = Estado.Muerto;
            else if (p < (PROB_MUERTE + PROB_RECUPERACION)) newGrid[r, c] = Estado.Recuperado;
            else newGrid[r, c] = Estado.Infectado;
        }
        else if (estado == Estado.Susceptible)
        {
            int infectadosVecinos = 0;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0) continue;
                    int nr = r + i, nc = c + j;
                    if (nr >= 0 && nr < N && nc >= 0 && nc < N)
                    {
                        if (oldGrid[nr, nc] == Estado.Infectado) infectadosVecinos++;
                    }
                }
            }

            if (infectadosVecinos > 0)
            {
                double probTotal = 1.0 - Math.Pow(1.0 - PROB_CONTAGIO, infectadosVecinos);
                if (rnd.NextDouble() < probTotal) newGrid[r, c] = Estado.Infectado;
                else newGrid[r, c] = Estado.Susceptible;
            }
            else newGrid[r, c] = Estado.Susceptible;
        }
        else
        {
            newGrid[r, c] = estado; 
        }
    }

    static void ExportarBinario(Estado[,] grid, int dia)
    {
        byte[] buffer = new byte[N * N];
        int idx = 0;
        for (int i = 0; i < N; i++)
            for (int j = 0; j < N; j++)
                buffer[idx++] = (byte)grid[i, j];
        
        File.WriteAllBytes($"output_frames/estado_{dia:D3}.bin", buffer);
    }
}