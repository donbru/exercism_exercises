""" check if the given year is a leap year"""
def leap_year(year):
    """ Return True if it's a leap year"""

    # get the edge case year % 400 out of the way, that makes the next checks easier
    if year % 400 == 0:
        return True

    # the year isn't evenly divisible by 400, so any divisible by 100 won't be leaps
    if year % 100 != 0 and year % 4 == 0:
        return True

    return False