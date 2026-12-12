using InterfaceApp;

Lada lada = new Lada("Granta");
Tesla tesla = new Tesla("3");
Toyota prius = new Toyota();



Transport t = lada;
IElectric el = prius;
IGasoline gas = prius;

el.Recharge();
gas.Refuel();

//Console.WriteLine(t is IElectric);
//Console.WriteLine(t is IGasoline);
//Console.WriteLine(t is Transport);
//Console.WriteLine(t is Lada);






