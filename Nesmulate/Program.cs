// See https://aka.ms/new-console-template for more information
using Nesmulate;
using Nesmulate.Enums;
using Nesmulate.Instructions.StatusChanges;

Registers r = new Registers();
r.Status = 0;
Console.WriteLine(r.Status.HasFlag(Status.Carry));
r.Status = (Status)1;
Console.WriteLine(r.Status.HasFlag(Status.Carry));
var clearCarryFlag = new ClearCarryFlag(r);
clearCarryFlag.Execute();
Console.WriteLine(r.Status.HasFlag(Status.Carry));

