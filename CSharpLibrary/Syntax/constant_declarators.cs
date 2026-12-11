//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule constant-declarators
	//

	[DataContract]
	public class	constant_declarators : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constant-declarators
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constant-declarators
		{
			g_constant_declarators_1 = 1,	// constant-declarator

			g_constant_declarators_2 = 2,	// constant-declarators ',' constant-declarator Left

		};
		#endregion
		#region production markers associated with the syntax rule constant-declarators

		// markers associated with production: constant-declarators -> constant-declarator

		public enum production_marker_1 : ushort
		{
			m_constant_declarator,
			final
		};

		// markers associated with production: constant-declarators -> constant-declarators ',' constant-declarator Left

		public enum production_marker_2 : ushort
		{
			m_constant_declarators,
			m_constant_declarator,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constant-declarators

		// Constructor declaration(s) associated with production(s) of syntax rule constant-declarators

		//
		// Constructor associated with the following production(s)
		// constant-declarators -> constant-declarator

		//

		public constant_declarators (constant_declarator p_constant_declarator) : base ((uint) ProductionID._constant_declarators_ID, (uint) production_kind.g_constant_declarators_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constant_declarator = p_constant_declarator;
		}

		//
		// Constructor associated with the following production(s)
		// constant-declarators -> constant-declarators ',' constant-declarator Left

		//

		public constant_declarators (constant_declarators p_constant_declarators, SyntaxTreeToken p_token, constant_declarator p_constant_declarator) : base ((uint) ProductionID._constant_declarators_ID, (uint) production_kind.g_constant_declarators_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_constant_declarators = p_constant_declarators;
			children[1] = m_comma = p_token;
			children[2] = m_constant_declarator = p_constant_declarator;
		}

		public constant_declarators () { }

		// Copy constructor

		public constant_declarators (constant_declarators p_constant_declarators) : base (p_constant_declarators.id, p_constant_declarators.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constant_declarators.appInfo;
			switch ((production_kind) p_constant_declarators.kind)
			{
				case production_kind.g_constant_declarators_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constant_declarator = (p_constant_declarators.m_constant_declarator != null) ? new constant_declarator (p_constant_declarators.m_constant_declarator) : null) != null) m_constant_declarator.parent = this;
					break;
				case production_kind.g_constant_declarators_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_constant_declarators = (p_constant_declarators.m_constant_declarators != null) ? new constant_declarators (p_constant_declarators.m_constant_declarators) : null) != null) m_constant_declarators.parent = this;
					if ((children [1] = m_comma = (p_constant_declarators.m_comma != null) ? new SyntaxTreeToken (p_constant_declarators.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_constant_declarator = (p_constant_declarators.m_constant_declarator != null) ? new constant_declarator (p_constant_declarators.m_constant_declarator) : null) != null) m_constant_declarator.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constant_declarators" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constant_declarators (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_constant_declarator?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constant-declarators

		// Content changing function(s) associated with production(s) of syntax rule constant-declarators

		//
		// Content changing function associated with following production(s)
		// constant-declarators -> constant-declarator

		//

		public void change(constant_declarator p_constant_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_declarators_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constant_declarator = p_constant_declarator;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// constant-declarators -> constant-declarators ',' constant-declarator Left

		//

		public void change(constant_declarators p_constant_declarators, SyntaxTreeToken p_token, constant_declarator p_constant_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_declarators_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_constant_declarators = p_constant_declarators;
			children [1] = m_comma = p_token;
			children [2] = m_constant_declarator = p_constant_declarator;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constant-declarators
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_constant_declarator != null) && node.m_constant_declarator.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constant-declarators

		//
		// emit production tree node associated with any production of syntax rule constant-declarators
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_constant_declarators_1:
						// emit syntax tree node associated with production
						// constant-declarators: constant-declarator

						s += " " + node.m_constant_declarator.Emit (depth - 1);
						break;
					case production_kind.g_constant_declarators_2:
						// emit syntax tree node associated with production
						// constant-declarators: constant-declarators ',' constant-declarator Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_constant_declarator.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constant-declarators
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "constant_declarators (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_constant_declarators_1:
						// emit syntax tree node associated with production
						// constant-declarators: constant-declarator

						str += node.m_constant_declarator.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_constant_declarators_2:
						// emit syntax tree node associated with production
						// constant-declarators: constant-declarators ',' constant-declarator Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_constant_declarator.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constant-declarators

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constant-declarators with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					constant_declarators.production_kind kind = (constant_declarators.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case constant_declarators.production_kind.g_constant_declarators_1:
							// traverse syntax tree node associated with production
							// constant-declarators: constant-declarator

							node.m_constant_declarator.Visit (visitor, appData);
							break;
						case constant_declarators.production_kind.g_constant_declarators_2:
							// traverse syntax tree node associated with production
							// constant-declarators: constant-declarators ',' constant-declarator Left

							node.m_comma.Visit (visitor, appData);
							node.m_constant_declarator.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (constant_declarators node = this; node != null; node = node.m_constant_declarators)
			{
				node.parent = parent;
				node.m_constant_declarator?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule constant-declarators
		//

		public void _init ()
		{
			m_constant_declarator = null;
			m_constant_declarators = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (constant_declarators p_constant_declarators, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<constant_declarators> stack = new Stack<constant_declarators> ();
			constant_declarators p_constant_declarators;
			for (p_constant_declarators = this; p_constant_declarators != null; p_constant_declarators = p_constant_declarators.m_constant_declarators)
				stack.Push (p_constant_declarators);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constant-declarators

		// counter of all nodes associated with syntax rule constant-declarators
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constant-declarators
		[DataMember (Name = "m_constant_declarator")] public constant_declarator m_constant_declarator { get; private set; }
		[DataMember (Name = "m_constant_declarators")] public constant_declarators m_constant_declarators { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constant-declarators

		// delegate function (callback) prototype associated with syntax rule constant-declarators
		public delegate bool constant_declarators_Callback (SyntaxTreeCallbackReason reason, constant_declarators.production_kind kind, constant_declarators p_constant_declarators);

		// event associated with syntax rule constant-declarators
		public event constant_declarators_Callback constant_declarators_Event;

		// event trigger associated with syntax rule constant-declarators
		public bool Raise_constant_declarators_Event (SyntaxTreeCallbackReason reason, constant_declarators.production_kind kind, constant_declarators p_constant_declarators)
		{
			bool? status = constant_declarators_Event?.Invoke (reason, kind, p_constant_declarators);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constant-declarators
		//
		// traverse syntax tree node associated with any production of syntax rule constant-declarators
		//

		public void Traverse (constant_declarators p_constant_declarators)
		{
			if (p_constant_declarators.isLocked())
				return;
			if (Raise_constant_declarators_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (constant_declarators.production_kind) p_constant_declarators.kind, p_constant_declarators))
				p_constant_declarators.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					constant_declarators.production_kind kind = (constant_declarators.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_constant_declarators_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case constant_declarators.production_kind.g_constant_declarators_1:
								// traverse syntax tree node associated with production
								// constant-declarators: constant-declarator

								if (Raise_constant_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_constant_declarator);
								node.turn_inc ();
								Raise_constant_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case constant_declarators.production_kind.g_constant_declarators_2:
								// traverse syntax tree node associated with production
								// constant-declarators: constant-declarators ',' constant-declarator Left

								if (Raise_constant_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_constant_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_constant_declarator);
								node.turn_inc ();
								Raise_constant_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_constant_declarators_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_constant_declarators_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (constant_declarators.production_kind) p_constant_declarators.kind, p_constant_declarators);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constant-declarators
		//

		public void TraverseCommon (constant_declarators p_constant_declarators)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_constant_declarators.kind, p_constant_declarators))
				p_constant_declarators.Iterate (null, (node, appData) =>
				{
					constant_declarators.production_kind kind = (constant_declarators.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case constant_declarators.production_kind.g_constant_declarators_1:
							// traverse syntax tree node associated with production
							// constant-declarators: constant-declarator

							TraverseCommon (node.m_constant_declarator);
							break;
						case constant_declarators.production_kind.g_constant_declarators_2:
							// traverse syntax tree node associated with production
							// constant-declarators: constant-declarators ',' constant-declarator Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_constant_declarator);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_constant_declarators.kind, p_constant_declarators);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constant-declarators

		//
		// create syntax tree node associated with production
		// constant-declarators: constant-declarator

		//

		public constant_declarators constant_declarators_1 (constant_declarator p_constant_declarator)
		{
			constant_declarators p_constant_declarators_ref = new constant_declarators(p_constant_declarator);
			p_constant_declarator.parent = p_constant_declarators_ref;
			Raise_constant_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_declarators.production_kind.g_constant_declarators_1, p_constant_declarators_ref);
			return p_constant_declarators_ref;
		}

		//
		// create syntax tree node associated with production
		// constant-declarators: constant-declarators ',' constant-declarator Left

		//

		public constant_declarators constant_declarators_2 (constant_declarators p_constant_declarators, SyntaxTreeToken p_token, constant_declarator p_constant_declarator)
		{
			constant_declarators p_constant_declarators_ref = new constant_declarators(p_constant_declarators, p_token, p_constant_declarator);
			p_constant_declarators.parent = p_constant_declarators_ref;
			p_token.parent = p_constant_declarators_ref;
			p_constant_declarator.parent = p_constant_declarators_ref;
			Raise_constant_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_declarators.production_kind.g_constant_declarators_2, p_constant_declarators_ref);
			return p_constant_declarators_ref;
		}
		#endregion
	};
}
