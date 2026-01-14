static void tambah(int a, int b)
{
    int c = 0;


    c = a + b;
    Console.WriteLine($"{a} + {b} = {c}");
}

static void kurang(int a, int b)
{
    int c = 0;


    c = a - b;
    Console.WriteLine($"{a} - {b} = {c}");
}

static void kali(int a, int b)
{
    int c = 0;


    c = a * b;
    Console.WriteLine($"{a} * {b} = {c}");
}

static void bagi(int a, int b)
{
    int c = 0;


    c = a / b;
    Console.WriteLine($"{a} / {b} = {c}");
}

tambah(12, 1);

tambah(969, 3);

kurang(970, 1);

kali(67, 13);

bagi(123, 30);