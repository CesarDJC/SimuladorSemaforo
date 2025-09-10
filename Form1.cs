namespace SimuladorSemaforo
{
    public partial class Form1 : Form
    {
        private KernelSemaphore semaforo;
        private int procesoId = 1;
        private Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            int recursos = (int)numRecursos.Value;
            if (recursos <= 0)
            {
                MessageBox.Show("Debes ingresar al menos 1 recurso.");
                return;
            }

            lstLog.Items.Clear();
            semaforo = new KernelSemaphore(recursos);
            procesoId = 1;

            for (int i = 0; i < 5; i++)
            {
                CrearProceso();
            }
        }

        private void btnAgregarProceso_Click(object sender, EventArgs e)
        {
            if (semaforo == null)
            {
                MessageBox.Show("Primero inicia la simulación.");
                return;
            }

            int recursos = (int)numRecursos.Value;
            semaforo = new KernelSemaphore(recursos);
            lstLog.Items.Clear();
            procesoId = 1;

           
            for (int i = 0; i < 5; i++) 
            {
                CrearProceso();
            }

            CrearProceso();
        }

        private void CrearProceso()
        {
            int id = procesoId++;
            Thread t = new Thread(() => ProcesoTrabajo(id));
            t.IsBackground = true;
            t.Start();
        }

        private void ProcesoTrabajo(int id)
        {
            string nombre = $"Proceso {id}";
            Log($"{nombre} intenta acceder al recurso...");

            semaforo.Wait(nombre, Log);

            Log($"{nombre} EN SECCIÓN CRÍTICA.");
            Thread.Sleep(rnd.Next(1000, 3000));

            Log($"{nombre} sale de la sección crítica.");
            semaforo.Signal(nombre, Log);
        }

        private void Log(string msg)
        {
            if (lstLog.InvokeRequired)
            {
                lstLog.Invoke(new Action<string>(Log), msg);
            }
            else
            {
                lstLog.Items.Add(msg);
                lstLog.TopIndex = lstLog.Items.Count - 1; 
            }
        }
    }

  
    public class KernelSemaphore
    {
        private int count; 
        private readonly object lockObj = new object();

        public KernelSemaphore(int initial)
        {
            count = initial;
        }

        public void Wait(string nombre, Action<string> log)
        {
            lock (lockObj)
            {
                while (count == 0) 
                {
                    log($"{nombre} BLOQUEADO. Esperando...");
                    Monitor.Wait(lockObj);
                    log($"{nombre} DESPIERTA.");
                }


                count--;
                log($"{nombre} entra (recursos restantes: {count})");
            }
        }

        public void Signal(string nombre, Action<string> log)
        {
            lock (lockObj)
            {
                count++; 
                log($"{nombre} libera recurso. Recursos ahora: {count}");
                Monitor.Pulse(lockObj); 
            }
        }
    

}
}
