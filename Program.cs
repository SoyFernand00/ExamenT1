using Examen;

ListaEnlazadaS listacar = new ListaEnlazadaS();

listacar.AgregaDosCarros("Toyota", 25, 2000, "Honda", 45, 1500);
listacar.AgregaDosCarros("Ford", 30, 2500, "Chevrolet", 20, 1800);
listacar.AgregaDosCarros("BMW", 40, 3000, "Audi", 35, 2200);
Console.WriteLine(listacar.toString());

ListaEnlazadaS listaFiltrada  = listacar.ListaSegunPuerta(25, 50);
Console.WriteLine(listaFiltrada.toString());
listacar.QuitaPenultimoCarro();
Console.WriteLine(listacar.toString());

ListaEnlazadaS lista2 = new ListaEnlazadaS();
lista2.AgregaDosCarros("Mercedes", 30, 3500, "Volkswagen", 25, 1600);


ListaEnlazadaS mezcla = listacar.MezclaParImpar(lista2);


Console.WriteLine("Lista original 1:");
Console.WriteLine(listacar.toString());

Console.WriteLine("Lista original 2:");
Console.WriteLine(lista2.toString());

Console.WriteLine("Lista mezcla:");
Console.WriteLine(mezcla.toString());