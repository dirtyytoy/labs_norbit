namespace Norbit.Study.Kgu.PracticeLib.Sorting;

/// <summary>
/// Собственный тип делегата: сравнивает два элемента.
/// </summary>
/// <typeparam name="T">Тип сравниваемых элементов.</typeparam>
/// <param name="left">Первый элемент.</param>
/// <param name="right">Второй элемент.</param>
/// <returns>Меньше нуля, если первый должен стоять раньше; ноль, если равны; больше нуля, если позже.</returns>
public delegate int ItemComparison<in T>(T left, T right);
