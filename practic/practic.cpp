#include <iostream>
using namespace std;

//задание 1
void printBits(int number) {
    cout << "Біти числа " << number << ": ";
    for (int i = 31; i >= 0; i--) {
        int bit = (number >> i) & 1;
        cout << bit;
        if (i % 4 == 0) cout << " ";
    }
    cout << endl;
}

// задание 2
void checkEvenOdd(int number) {
    if (number & 1) {
        cout << number << " є непарним" << endl;
    }
    else {
        cout << number << " є парним" << endl;
    }
}

// задание 3
int clearBit(int number, int index) {
    int mask = ~(1 << index);
    return number & mask;
}

int main() {
    int num;
    int bitIndex;

    cout << "Задание 1: Введіть число: ";
    cin >> num;

    printBits(num);

    checkEvenOdd(num);

    // Задание 2
    cout << "Задание 2: Введіть індекс біта для очищення (0-31): ";
    cin >> bitIndex;

    // Задание 3
    int result = clearBit(num, bitIndex);
    cout << "Задание 3: Число після очищення біта: " << result << endl;
    printBits(result);

    return 0;
}