"""
Armstrong number exercise from Exercism
https://exercism.org/tracks/python/exercises/armstrong-numbers
"""

def is_armstrong_number(number):
    '''
    Returns true if the given number is an Armstrong number
    See https://exercism.org/tracks/python/exercises/armstrong-numbers for more information
    '''
    str_num = str(number)

    total = 0 
    for cur_digit in str_num:
        total += int(cur_digit) ** len(str_num)

    return total == number
