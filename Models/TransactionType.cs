namespace Daftar.Models;

public enum TransactionType
{
    Give = 0, // I gave money to person -> +balance (Owed to me)
    Take = 1  // I took money from person -> -balance (I owe them)
}
