// See https://aka.ms/new-console-template for more information
class Robort
{
    public string Nombre{get;set;}
    
    public string Modelo{get;set;}
    
    public Robort(string nombre,string modelo)
    {
        Nombre=nombre;
        Modelo=modelo;
    }
    public virtual void ObtenerNombre()
    {
        System.Console.WriteLine($"EL NOMBRE ES{Nombre}");
    }
    public virtual void ObtenerModelo()
    {
        System.Console.WriteLine($"EL MODELO ES{Modelo}");
    }
}
    class R2D2:Robort
    {
        public int Energia{get;set;}
        
        public R2D2(int energia,string nombre,string modelo):base(nombre,modelo)
        {
        Energia =energia;

        }
            public  override void  ObtenerNombre()
    {
        System.Console.WriteLine($"EL NOMBRE ES{Nombre}");

    }
        public override void ObtenerModelo()
    {
        System.Console.WriteLine($"EL MODELO ES{Modelo}");
    }
        public  void ActivarRadar()
    {
        System.Console.WriteLine($"R2D2 ha activado el radar");
    }
        public  void Rodar()
    {
        System.Console.WriteLine($"R2D2 esta rodando");
    }

    }

    class C3P0:Robort
    {
        public int Idiomas{get;set;}
        
        public C3P0(int idiomas,string nombre,string modelo):base(nombre,modelo)
    {
        Idiomas=idiomas;
    }
    public override void ObtenerNombre()
    {
        System.Console.WriteLine($"EL NOMBRE ES{Nombre}");
    }
    public override void ObtenerModelo()
    {
        System.Console.WriteLine($"EL Modelo ES{Modelo}");
    }
    public  void AnadarIdioma(int idiomas)
    {
        Idiomas= Idiomas+idiomas;
        System.Console.WriteLine($"C3P0 abrenad un idioma nuevo total es{ Idiomas}");
    }
        public  void Saludar()
    {
        
        System.Console.WriteLine($"HOLA GENTE COMO ESTAN");
    }

    }
    

    class BBB:Robort
    {
    
        public int Blidaje{get;set;}
    
    
    public BBB(int blidaje,string nombre,string modelo) :base(nombre,modelo)
    {
    
    Blidaje=blidaje;
    
    }
    public override void ObtenerNombre()
    {
        System.Console.WriteLine($"EL NOMBRE ES{Nombre}");
    }
    public override void ObtenerModelo()
    {
        System.Console.WriteLine($"EL Modelo ES{Modelo}");
    }
    public  void ActivarArmas()
    {
        
        System.Console.WriteLine($"he actividado los armas");
    }
    public  void Disparar()
    {
        
        System.Console.WriteLine($"he dispado de el armas");
    }

    }
    
    class Program
    {
            static void Main(string[] args)
    {
        R2D2 r1=new R2D2(25,"smart","elcreidad");
        C3P0 r2=new C3P0(2,"prof","educacion");
        BBB r3=new BBB(23,"snipar","muertador");
        Robort[] Arrey=new Robort[]{r1,r2,r3};;
        
        foreach (var item in Arrey)
        {
            item.ObtenerNombre();
            item.ObtenerModelo();
             }
        r1.ActivarRadar();
        r1.Rodar();
        r2.AnadarIdioma(3);
        r2.Saludar();
        r3.ActivarArmas();
        r3.Disparar();


    }

    }
    


