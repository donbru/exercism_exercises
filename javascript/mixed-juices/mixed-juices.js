// @ts-check
//
// The line above enables type checking for this file. Various IDEs interpret
// the @ts-check directive. It will give you helpful autocompletion when
// implementing this exercise.

/**
 * Determines how long it takes to prepare a certain juice.
 *
 * @param {string} name
 * @returns {number} time in minutes
 */
export function timeToMixJuice(name) {
  switch (name)
  {
    case 'Pure Strawberry Joy':
        return 0.5; 
        break;
    case 'Energizer':
    case 'Green Garden':
      return 1.5; 
      break; 
    case 'Tropical Island': 
      return 3; 
      break; 
    case 'All or Nothing':
      return 5; 
      break;
    default:
        return 2.5; 
        break; 
  }
}

/**
 * Calculates the number of limes that need to be cut
 * to reach a certain supply.
 *
 * @param {number} wedgesNeeded
 * @param {string[]} limes
 * @returns {number} number of limes cut
 */
export function limesToCut(wedgesNeeded, limes) {
  if (limes.length == 0 || wedgesNeeded == 0)
    return 0; 
    
  var wedgesSoFar = 0; 
  var limeIndex = 0; 

  //loop through limes until number of wedges is reached, or
  //it runs out of limes. Both conditions are checked in the while statement
  while (wedgesSoFar < wedgesNeeded && limeIndex < limes.length)
  {
    switch (limes[limeIndex++])
    {
      case 'small':
        wedgesSoFar += 6; 
        break; 
      case 'medium':
          wedgesSoFar += 8; 
          break;
      case 'large':
          wedgesSoFar += 10; 
          break; 
    }
  }
  return limeIndex; 
}

/**
 * Determines which juices still need to be prepared after the end of the shift.
 *
 * @param {number} timeLeft
 * @param {string[]} orders
 * @returns {string[]} remaining orders after the time is up
 */
export function remainingOrders(timeLeft, orders) {
  var minutesUsed = 0; 

  //loop through orders, incrementing the number of minutes used 
  //until it reaches or exceeds timeLeft (it can exceed timeLeft
  //per the requirements). 
  for (let order = 0; order < orders.length; order++)
  {
    minutesUsed += timeToMixJuice(orders[order]); 
    
    //if no time left, return any remaining orders. if out of orders,
    //return empty aray.
    if (minutesUsed >= timeLeft)
      return (order + 1 < orders.length) ? orders.slice(order + 1) : []
  }

  return []; 

}
