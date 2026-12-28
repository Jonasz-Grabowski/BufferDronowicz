using UnityEngine;
//Abstraktyjna klasa po ktorej musisz dziedziczyc i przeslonic metode GetPropellerSpeed, ktora zwraca predkosci krecenia sie smigiel
public abstract class DroneInput
{
    //metody dziedziczace po tej metodzie powinny zwracac Vector4 z wspolrzednymi z przedzialu [0, 1] gdzie 0 oznacza zerowa moc smigla a 1 oznacza maksymalna
    public abstract Vector4 GetPropellerSpeed();

}