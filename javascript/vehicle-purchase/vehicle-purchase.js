// @ts-check
//
// The line above enables type checking for this file. Various IDEs interpret
// the @ts-check directive. It will give you helpful autocompletion when
// implementing this exercise.

const vehiclesThatRequireLicense = ['car', 'truck']; 
const NEWER_CAR_DEPRECIATION_RATE = .80;
const MID_AGE_CAR_DEPRECIATION_RATE = .70; 
const OLDER_CAR_DEPRECIATION_RATE = .50; 

const MID_AGE_CAR_MIN_AGE = 3;
const OLDER_CAR_MIN_AGE = 11; 

/**
 * Determines whether or not you need a license to operate a certain kind of vehicle.
 *
 * @param {string} kind
 * @returns {boolean} whether a license is required
 */
export function needsLicense(kind) {
  return vehiclesThatRequireLicense.includes(kind); 
  
  /* also works from first iteration 
  ** return vehiclesThatRequireLicense.indexOf(kind) != -1; 
  */

  /* also works
  ** return kind === 'car' || kind == 'truck';   
  */
}

/**
 * Helps choosing between two options by recommending the one that
 * comes first in dictionary order.
 *
 * @param {string} option1
 * @param {string} option2
 * @returns {string} a sentence of advice which option to choose
 */
export function chooseVehicle(option1, option2) {

  return (option1 < option2 ? option1 : option2) + ' is clearly the better choice.';

  /* also works: 
  ** default the better choice to option1, and change it if needed 
  ** var betterChoice = option1; 
  **
  ** if (option1 > option2)
  **     betterChoice = option2; 
  **
  ** return betterChoice + ' is clearly the better choice.';
  */
}

/**
 * Calculates an estimate for the price of a used vehicle in the dealership
 * based on the original price and the age of the vehicle.
 *
 * @param {number} originalPrice
 * @param {number} age
 * @returns {number} expected resell price in the dealership
 */
export function calculateResellPrice(originalPrice, age) {
  //I prefer early returns rather than if/else/else here
  if (age > 0 && age < MID_AGE_CAR_MIN_AGE)
    return originalPrice * NEWER_CAR_DEPRECIATION_RATE; 

  if (age >= OLDER_CAR_MIN_AGE)
    return originalPrice * OLDER_CAR_DEPRECIATION_RATE; 

  return originalPrice * MID_AGE_CAR_DEPRECIATION_RATE; 

  /*this works also
  ** if (age > 0 && age < MID_AGE_CAR_MIN_AGE)
  ** {
  **   return originalPrice * NEWER_CAR_DEPRECIATION_RATE; 
  ** }
  ** else if (age >= OLDER_CAR_MIN_AGE)
  ** {
  **   return originalPrice * OLDER_CAR_DEPRECIATION_RATE; 
  ** }
  ** else
  ** {
  **   return originalPrice * MID_AGE_CAR_DEPRECIATION_RATE; 
  ** }
  */
}
