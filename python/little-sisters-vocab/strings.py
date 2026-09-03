"""Functions for creating, transforming, and adding prefixes to strings."""


def add_prefix_un(word):
    """Take the given word and add the 'un' prefix.

    Parameters:
        word (str): The root word.

    Returns:
        str: Root word prepended with 'un'.
    """

    return 'un' + word


def make_word_groups(vocab_words):
    """Transform a list containing a prefix and words.

    Parameters:
        vocab_words (list[str]): Vocabulary words with prefix at first index.

    Returns:
        str: Prefix followed by vocabulary words with prefix applied.

    This function takes a `vocab_words` list of strings and returns a string
    with the prefix and the words with prefix applied, separated by ' :: '.

    Examples:
        >>> list('en', 'close', 'joy', 'lighten')
        'en :: enclose :: enjoy :: enlighten'.

    """

    #I can see in some of the other solutions that people were using join here, and some
    #  compound commands (mixing join with for, e.g.)
    #This code is simple enough, easy to debug, easy to understand
    #The instructions imply that using 'for' isn't a desired solution. 
    results = vocab_words[0] 
    for word in vocab_words[1:]:
        results += ' :: ' + vocab_words[0] + word

    return results


def remove_suffix_ness(word):
    """Remove the suffix from the word while keeping spelling in mind.

    Parameters:
        word (str): Word to remove suffix from.

    Returns:
        str: Word with suffix removed & spelling adjusted.

    Examples:
        >>> remove_suffix_ness('heaviness')
        'heavy'

        >>> remove_suffix_ness('sadness')
        'sad'

    """

    #remove the last four letters from the input word
    result = word[:-4] 

    #if last letter is 'i', create a new string by chopping off the last character and adding 'y'
    if result[-1] == 'i':
        result = result[0:-1] + 'y'

    return result 


def adjective_to_verb(sentence, index):
    """Change the adjective within the sentence to a verb.

    Parameters:
        sentence (str): The word used in a sentence as an adjective.
        index (int): Index of the adjective to remove and transform.

    Returns:
        str: The extracted adjective in verb form.

    Examples:
        >>> adjective_to_verb('It got dark as the sun set.', 2)
        'darken'

        >>> adjective_to_verb('The ink stains her fingers black.', -1)
        'blacken'

    """
    #split the sentend into works and get the indexed word. 
    #remove a period from the word, if it has one. 
    return sentence.split(' ')[index].replace('.', '') + 'en'
