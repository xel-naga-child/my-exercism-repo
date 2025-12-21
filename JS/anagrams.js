//
// This is only a SKELETON file for the 'Anagram' exercise. It's been provided as a
// convenience to get you started writing code faster.
//

const mapChars = (word) => {
  const lowerWord = word.toLowerCase();
  let charMap = new Map();

  for (const c of lowerWord) {
    if (charMap.has(c)) charMap.set(c, charMap.get(c) + 1);
    else charMap.set(c, 1);
  }

  return charMap;
};

const filtersAnagrams = (targetWordMap, wordArray) => {

  let anagrams = [];

  wordArray.forEach((candidateWord) => {
    const candidateWordMap = mapChars(candidateWord);
    let hasSameCharCount = true;

    if (targetWordMap.size === candidateWordMap.size) {
      for (const [key, value] of targetWordMap) {
        if (targetWordMap.get(key) !== candidateWordMap.get(key))
          hasSameCharCount = false;
      }
    } else hasSameCharCount = false;

    if (hasSameCharCount) anagrams.push(candidateWord);
  });

  return anagrams;
};

export const findAnagrams = (targetWord, wordArray) => {
  let targetWordMap = mapChars(targetWord);
  
  wordArray = wordArray.filter(
    (w) => w.toLowerCase() !== targetWord.toLowerCase()
  );

  return filtersAnagrams(targetWordMap, wordArray);
};
