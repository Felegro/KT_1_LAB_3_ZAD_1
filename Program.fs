// Lecture1 - создание списка
let numbers = [123; 45; 6789; 12]

// Lecture2 - функция высшего порядка List.map
let getProductOfDigits num =
    let rec productDigits n acc =
        if n = 0 then acc
        else productDigits (n / 10) (acc * (n % 10))
    if num = 0 then 0 else productDigits num 1

// Lecture1 - применение List.map к списку
let products = List.map getProductOfDigits numbers

// Lecture1 - вывод результатов
printfn "Исходный список: %A" numbers
printfn "Произведения цифр: %A" products