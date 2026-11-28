Castle Crash - VR Project Development Report

Intro
With the theme of tabletop, I decided to take inspiration from an old angry birds star wars board game my brother and I played as kids. The player operates a catapult to knock down a castle and try to get a high score with only three shots. My main focus was having it so that the catapult was fully operated with the controllers, rather than relying on buttons that do set inputs.

The final game has a fully operational catapult, projectile physics, blocks that report when they consider themselves ‘knocked’, as well as the gamified element, scoring and ammunition management.

Technical Development

Tools Used
The basic XR setup was lifted from our class tutorials in order to give myself a familiar environment to work with. I researched the other elements that come with Unity's XR Interaction Toolkit to find other parts I could use to create my game. Some of the ones I would end up using a lot were XR Grab Interactable, XR Simple Interactable and XR Socket Interactor.

Catapult System Development
The catapult system is the main technical feature of the project. The idea is that the player would have to physically pull back the arm to aim and control the speed of their shots. The further back you pull, the higher and more powerful the shot.

The CatapultController script manages a majority of the catapults function. It tracks the position of the players controller once grabbed and the calculates the angle the arm has been pulled. When released, it returns to its resting position. A firing threshold variable decides if the catapult has been pulled back far enough to warrant firing. If so, the strength of the shot is calculated and the velocity is applied to the ball.

The other script that controls the catapult is CatapultRotationController. It works on a similar system as the arm, where the player has to physically grab the catapult base to aim it.

Projectile System

The projectile system handles the cannonballs that are loaded into the catapult. I used an XR Socket Interactor so that the player can load a cannonball into the catapult without needing to manually position it.
The Projectile script manages the cannonball itself. It handles the launch, Rigidbody physics and resetting the projectile to its original position. When the catapult fires, the projectile is released from the socket and its Rigidbody is made non-kinematic so that Unity's physics system can control its movement.
One issue I encountered was that the socket would sometimes grab the projectile again immediately after it had been fired. To get around this, I made it so that the socket is temporarily disabled after releasing the cannonball. This gives the projectile enough time to move away before the socket becomes active again.

Castle and Scoring System

The castle is made up of individual blocks which use physics to react when hit by the cannonballs. Each block has its own script to manage its behaviour and determine when it has been knocked over.
I wanted the game to have more of an objective than simply knocking down the castle, so I also implemented a scoring and ammunition system. The player starts with three shots and is awarded points when blocks are successfully knocked down.
The GameManager script handles these systems. It keeps track of the current score and remaining ammunition, as well as updating the UI to show the player their progress. It also manages messages that appear during gameplay, such as when the player runs out of ammunition or fires a shot.

Reset System

I implemented a reset system so that the player does not have to restart the entire application after finishing a round. The GameManager contains a ResetGame method which restores the score and ammunition, resets the castle blocks and returns the projectiles and catapult to their starting positions.
I created a separate ResetButton script for the physical reset button. Rather than using a controller ray or a normal UI button, I wanted the player to simply touch the button with their hand to activate it. This uses a trigger collider to detect when the player's controller enters the button's area. This was a relatively simple addition, but it helped keep the interaction style consistent with the rest of the game.

Technical Difficulties

One of the main difficulties I encountered was getting the catapult arm to rotate around the correct point. Initially, the arm was rotating around its centre instead of the hinge. This was caused by the pivot and arm references not being set up correctly. I fixed this by changing the hierarchy and making sure the CatapultPivot was being rotated rather than the arm mesh itself.
Another issue was getting the projectile to release correctly from the socket. The socket would sometimes continue interacting with the cannonball after it had been fired, preventing it from travelling properly. I had to experiment with releasing the object through the XR Interaction Manager and temporarily disabling the socket to prevent it from immediately selecting the projectile again.
I also encountered problems with Rigidbody settings. Some objects needed to be kinematic while being controlled by the XR system, but needed to become non-kinematic when physics was supposed to take over. Getting this balance right took some testing, particularly with the cannonballs and the VR controller colliders.
Setting up the physical reset button also caused some problems initially. The trigger events were not being detected because the objects involved did not have the necessary Rigidbody components. I resolved this by adding the appropriate physics components and checking that the colliders and tags were correctly assigned.
Finally, getting the VR setup working on Linux was another challenge. I had to configure OpenXR and WiVRn before I could reliably test the project using the Quest 3. This took some additional troubleshooting outside of the actual game development.

Limitations and Possible Improvements

Although the main gameplay systems are working, there are still areas that could be improved. The game currently has a relatively simple environment and could benefit from more detailed models, improved textures and additional visual effects.
The castle could also be expanded with different layouts and block types to make each round more interesting. Another possible improvement would be adding sound effects for the catapult, cannonball impacts and blocks being knocked over.
The projectile physics could also use further balancing. The launch force and catapult pull distance need to feel consistent and give the player enough control to make accurate shots.
There is also room to improve the feedback given to the player. For example, adding animations to the reset button and more noticeable effects when blocks are destroyed would make the game feel more polished.

Reflection

I found this project particularly useful for learning more about Unity's XR Interaction Toolkit and how it can be used to create physical interactions in VR. Before starting, I was more familiar with standard Unity interactions, so having to work with tracked controllers, XR interactables and physics was a good learning experience.
I think the most successful part of the project was getting the catapult to work through physical interaction. Rather than simply pressing a button to fire, the player has to grab the arm, pull it back and release it. This was the main idea I wanted to achieve when I first started the project, and I am happy with how it turned out.
A lot of the development time was spent troubleshooting smaller issues. Problems with pivots, Rigidbody settings, socket interactions and controller colliders sometimes took longer to solve than expected. However, working through these issues helped me understand how the different Unity systems interact with each other.
If I were to continue working on the project, I would focus on improving the overall presentation and adding more gameplay content. I would also like to spend more time balancing the catapult so that aiming and controlling the strength of shots feels as natural as possible.
Overall, I am happy with the progress made during the project. I was able to take an initial idea based on a tabletop game and turn it into a playable VR prototype with several interacting systems. The project gave me a better understanding of VR development and the importance of testing and refining interactions throughout development.


