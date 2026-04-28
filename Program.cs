using Examen;

ListaEnlazadaS lista = new ListaEnlazadaS();

lista.AgregaDosCarros("Toyota", 25, 2000, "Honda", 45, 1500);
lista.AgregaDosCarros("Ford", 30, 2500, "Chevrolet", 20, 1800);
lista.AgregaDosCarros("BMW", 40, 3000, "Audi", 35, 2200);
Console.WriteLine(lista.toString());

//ListaEnlazadaS listaFiltrada  = lista.ListaSegunPuerta(25, 50);
//Console.WriteLine(listaFiltrada.toString());
lista.QuitaPenultimoCarro();
Console.WriteLine(lista.toString());
/*
ListaEnlazadaS lista2 = new ListaEnlazadaS();
lista2.AgregaDosCarros("Mercedes", 30, 3500, "Volkswagen", 25, 1600);
lista.MezclaParImpar(lista2);
Console.WriteLine(lista2.toString());
Console.WriteLine(lista.MezclaParImpar(lista2));*/
