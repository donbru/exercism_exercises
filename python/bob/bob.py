"""Bob exercise from Exercism for Python."""
def response(hey_bob):

    # strip leading or trailing whitespace before continuing
    hey_bob = hey_bob.strip()

    # get the empty string out of the way (i.e. "silence")
    if hey_bob == "":
        return "Fine. Be that way!"

    # unit tests indicate that questions/input without letters should be treated differently
    # https://stackoverflow.com/questions/9072844/how-can-i-check-if-a-string-contains-any-letters-from-the-alphabet
    has_letters = any(character.isalpha() for character in hey_bob.replace(" " , ""))

    is_yelling = hey_bob.upper() == hey_bob
    is_question = hey_bob[-1] == "?"

    # two options for yelling - one is a question and one is not
    # this only applies if there are letters in the question/statement
    if is_yelling and has_letters:
        if is_question:
            return "Calm down, I know what I'm doing!"
        
        return "Whoa, chill out!"

    # remaining question option - Bob replies "Sure."
    if is_question:
        return "Sure."

    return "Whatever."

    
        
        
