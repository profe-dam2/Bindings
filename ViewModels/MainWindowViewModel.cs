using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using Bindings.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bindings.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    // Tenemos que poner el decorador
    // La variable u objeto tiene que ser privado
    // Tiene que empezar por minuscula
    // No tiene que tener get y set
    [ObservableProperty]
    private string mensaje  = string.Empty;

    [ObservableProperty] private bool avanzadas = false;
    
    [ObservableProperty] private ObservableCollection<Boligrafo> boligrafos = new();
    
    [ObservableProperty] private bool modoEditar = false;
    [ObservableProperty] private bool modoCrear = true;
    
    
    public string Greeting { set; get; } = "FORMULARIO";
    public string Saludo { set; get; } = "Saludo para la clase";
    
    [ObservableProperty]
    private Boligrafo boli = new();

    [ObservableProperty] private Boligrafo boliSeleccionado = new ();
    
    public List<string> ListaColores { set; get; }

    public MainWindowViewModel()
    {
        CargarCombo();
        CargarBolis();
    }

    [RelayCommand]
    public void ComprobarFecha()
    {
        CheckDate();
    }
    
    private bool CheckDate()
    {
        if (Boli.Fecha < DateTime.Today)
        {
            Mensaje = "La fecha no puede ser inferior a hoy";
            return false;
        }
        else
        {
            Mensaje = "";
            return true;
        }
    }

    private void CargarBolis()
    {
        Boligrafo boli = new Boligrafo();
        boli.Codigo = "3214341";
        boli.Color = "Verde";
        Boligrafos.Add(boli);
        
        Boligrafo boli2 = new Boligrafo();
        boli2.Codigo = "43dfg";
        boli2.Color = "Azul";
        Boligrafos.Add(boli2);
        
        Boligrafo boli3 = new Boligrafo();
        boli3.Codigo = "423423";
        boli3.Color = "Rojo";
        Boligrafos.Add(boli3);
        
    }

    [RelayCommand]
    public void CargarBoliSeleccionado()
    {
        Boli = BoliSeleccionado;
        ModoCrear = false;
        ModoEditar = true;
    }

    [RelayCommand]
    public void MostrarOpcionesAvanzadas()
    {
        if (Avanzadas)
        {
            Avanzadas = false;
        }
        else
        {
            Avanzadas = true;
        }
        
    }
    
    private void CargarCombo()
    {
        ListaColores =new()
        {
            "Rojo", "Naranja", "Verde"
        };
        Boli.Color = ListaColores[0];
    }

    [RelayCommand]
    public void EstadoInicialCheck(object parameter)
    {
        // Castear el parametro a checkbox
        CheckBox check =  (CheckBox)parameter;
        
        // Establecer valores iniciales
        if (check.IsChecked == true)
        {
            check.Foreground = Brushes.Black;
            check.FontWeight = FontWeight.Normal;
        }
        else
        {
            check.Foreground = Brushes.Red;
            check.FontWeight = FontWeight.Bold;
        }
    }
    
    [RelayCommand]
    public void MostrarBoli(object parameter)
    {
        bool okCheckFecha = CheckDate();

        if (okCheckFecha == false)
        {
            return;
        }
        
        if (!CheckDate())
        {
            return;
        }
        
        CheckBox check =  (CheckBox)parameter;
        
        if (check.IsChecked is false)
        {
            Mensaje = "Debes marcar el check";
            Console.WriteLine("Debes marcar el check");
            check.Foreground = Brushes.Red;
            check.FontWeight = FontWeight.Bold;
            return;
        }
        
        if (string.IsNullOrWhiteSpace(Boli.Codigo))
        {
            Mensaje = "Debes indicar un código";
           Console.WriteLine("Debes indicar un código"); 
        }
        else
        {
            // SE CREA EL BOLI
            Console.WriteLine(Boli.Codigo+" "+Boli.Color);
            Mensaje = String.Empty;
            Boligrafos.Add(Boli);
            Boli = new Boligrafo();
            check.IsChecked = false;
        }
        
    }


}