
export const isArmstrongNumber = (candidateNumber) => {
  var candidateString = String(candidateNumber); 
  let total = 0n; 

  for (let index = 0; index < candidateString.length; index++)
    total += BigInt(candidateString[index]) ** BigInt(candidateString.length); 

  return total === BigInt(candidateNumber); 
};


