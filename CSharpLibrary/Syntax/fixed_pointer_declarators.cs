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
	// class associated with syntax rule fixed-pointer-declarators
	//

	[DataContract]
	public class	fixed_pointer_declarators : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-pointer-declarators
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-pointer-declarators
		{
			g_fixed_pointer_declarators_1 = 1,	// fixed-pointer-declarator

			g_fixed_pointer_declarators_2 = 2,	// fixed-pointer-declarators ',' fixed-pointer-declarator Left

		};
		#endregion
		#region production markers associated with the syntax rule fixed-pointer-declarators

		// markers associated with production: fixed-pointer-declarators -> fixed-pointer-declarator

		public enum production_marker_1 : ushort
		{
			m_fixed_pointer_declarator,
			final
		};

		// markers associated with production: fixed-pointer-declarators -> fixed-pointer-declarators ',' fixed-pointer-declarator Left

		public enum production_marker_2 : ushort
		{
			m_fixed_pointer_declarators,
			m_fixed_pointer_declarator,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-pointer-declarators

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-pointer-declarators

		//
		// Constructor associated with the following production(s)
		// fixed-pointer-declarators -> fixed-pointer-declarator

		//

		public fixed_pointer_declarators (fixed_pointer_declarator p_fixed_pointer_declarator) : base ((uint) ProductionID._fixed_pointer_declarators_ID, (uint) production_kind.g_fixed_pointer_declarators_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_fixed_pointer_declarator = p_fixed_pointer_declarator;
		}

		//
		// Constructor associated with the following production(s)
		// fixed-pointer-declarators -> fixed-pointer-declarators ',' fixed-pointer-declarator Left

		//

		public fixed_pointer_declarators (fixed_pointer_declarators p_fixed_pointer_declarators, SyntaxTreeToken p_token, fixed_pointer_declarator p_fixed_pointer_declarator) : base ((uint) ProductionID._fixed_pointer_declarators_ID, (uint) production_kind.g_fixed_pointer_declarators_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_fixed_pointer_declarators = p_fixed_pointer_declarators;
			children[1] = m_comma = p_token;
			children[2] = m_fixed_pointer_declarator = p_fixed_pointer_declarator;
		}

		public fixed_pointer_declarators () { }

		// Copy constructor

		public fixed_pointer_declarators (fixed_pointer_declarators p_fixed_pointer_declarators) : base (p_fixed_pointer_declarators.id, p_fixed_pointer_declarators.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_pointer_declarators.appInfo;
			switch ((production_kind) p_fixed_pointer_declarators.kind)
			{
				case production_kind.g_fixed_pointer_declarators_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_fixed_pointer_declarator = (p_fixed_pointer_declarators.m_fixed_pointer_declarator != null) ? new fixed_pointer_declarator (p_fixed_pointer_declarators.m_fixed_pointer_declarator) : null) != null) m_fixed_pointer_declarator.parent = this;
					break;
				case production_kind.g_fixed_pointer_declarators_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_fixed_pointer_declarators = (p_fixed_pointer_declarators.m_fixed_pointer_declarators != null) ? new fixed_pointer_declarators (p_fixed_pointer_declarators.m_fixed_pointer_declarators) : null) != null) m_fixed_pointer_declarators.parent = this;
					if ((children [1] = m_comma = (p_fixed_pointer_declarators.m_comma != null) ? new SyntaxTreeToken (p_fixed_pointer_declarators.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_fixed_pointer_declarator = (p_fixed_pointer_declarators.m_fixed_pointer_declarator != null) ? new fixed_pointer_declarator (p_fixed_pointer_declarators.m_fixed_pointer_declarator) : null) != null) m_fixed_pointer_declarator.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_pointer_declarators" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_pointer_declarators (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_fixed_pointer_declarator?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-pointer-declarators

		// Content changing function(s) associated with production(s) of syntax rule fixed-pointer-declarators

		//
		// Content changing function associated with following production(s)
		// fixed-pointer-declarators -> fixed-pointer-declarator

		//

		public void change(fixed_pointer_declarator p_fixed_pointer_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_pointer_declarators_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_fixed_pointer_declarator = p_fixed_pointer_declarator;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// fixed-pointer-declarators -> fixed-pointer-declarators ',' fixed-pointer-declarator Left

		//

		public void change(fixed_pointer_declarators p_fixed_pointer_declarators, SyntaxTreeToken p_token, fixed_pointer_declarator p_fixed_pointer_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_pointer_declarators_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_fixed_pointer_declarators = p_fixed_pointer_declarators;
			children [1] = m_comma = p_token;
			children [2] = m_fixed_pointer_declarator = p_fixed_pointer_declarator;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-pointer-declarators
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_fixed_pointer_declarator != null) && node.m_fixed_pointer_declarator.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-pointer-declarators

		//
		// emit production tree node associated with any production of syntax rule fixed-pointer-declarators
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_fixed_pointer_declarators_1:
						// emit syntax tree node associated with production
						// fixed-pointer-declarators: fixed-pointer-declarator

						s += " " + node.m_fixed_pointer_declarator.Emit (depth - 1);
						break;
					case production_kind.g_fixed_pointer_declarators_2:
						// emit syntax tree node associated with production
						// fixed-pointer-declarators: fixed-pointer-declarators ',' fixed-pointer-declarator Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_fixed_pointer_declarator.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-pointer-declarators
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "fixed_pointer_declarators (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_fixed_pointer_declarators_1:
						// emit syntax tree node associated with production
						// fixed-pointer-declarators: fixed-pointer-declarator

						str += node.m_fixed_pointer_declarator.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_fixed_pointer_declarators_2:
						// emit syntax tree node associated with production
						// fixed-pointer-declarators: fixed-pointer-declarators ',' fixed-pointer-declarator Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_fixed_pointer_declarator.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-pointer-declarators

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-declarators with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					fixed_pointer_declarators.production_kind kind = (fixed_pointer_declarators.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case fixed_pointer_declarators.production_kind.g_fixed_pointer_declarators_1:
							// traverse syntax tree node associated with production
							// fixed-pointer-declarators: fixed-pointer-declarator

							node.m_fixed_pointer_declarator.Visit (visitor, appData);
							break;
						case fixed_pointer_declarators.production_kind.g_fixed_pointer_declarators_2:
							// traverse syntax tree node associated with production
							// fixed-pointer-declarators: fixed-pointer-declarators ',' fixed-pointer-declarator Left

							node.m_comma.Visit (visitor, appData);
							node.m_fixed_pointer_declarator.Visit (visitor, appData);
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
			for (fixed_pointer_declarators node = this; node != null; node = node.m_fixed_pointer_declarators)
			{
				node.parent = parent;
				node.m_fixed_pointer_declarator?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule fixed-pointer-declarators
		//

		public void _init ()
		{
			m_fixed_pointer_declarator = null;
			m_fixed_pointer_declarators = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (fixed_pointer_declarators p_fixed_pointer_declarators, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<fixed_pointer_declarators> stack = new Stack<fixed_pointer_declarators> ();
			fixed_pointer_declarators p_fixed_pointer_declarators;
			for (p_fixed_pointer_declarators = this; p_fixed_pointer_declarators != null; p_fixed_pointer_declarators = p_fixed_pointer_declarators.m_fixed_pointer_declarators)
				stack.Push (p_fixed_pointer_declarators);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-pointer-declarators

		// counter of all nodes associated with syntax rule fixed-pointer-declarators
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-pointer-declarators
		[DataMember (Name = "m_fixed_pointer_declarator")] public fixed_pointer_declarator m_fixed_pointer_declarator { get; private set; }
		[DataMember (Name = "m_fixed_pointer_declarators")] public fixed_pointer_declarators m_fixed_pointer_declarators { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-pointer-declarators

		// delegate function (callback) prototype associated with syntax rule fixed-pointer-declarators
		public delegate bool fixed_pointer_declarators_Callback (SyntaxTreeCallbackReason reason, fixed_pointer_declarators.production_kind kind, fixed_pointer_declarators p_fixed_pointer_declarators);

		// event associated with syntax rule fixed-pointer-declarators
		public event fixed_pointer_declarators_Callback fixed_pointer_declarators_Event;

		// event trigger associated with syntax rule fixed-pointer-declarators
		public bool Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason reason, fixed_pointer_declarators.production_kind kind, fixed_pointer_declarators p_fixed_pointer_declarators)
		{
			bool? status = fixed_pointer_declarators_Event?.Invoke (reason, kind, p_fixed_pointer_declarators);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-pointer-declarators
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-declarators
		//

		public void Traverse (fixed_pointer_declarators p_fixed_pointer_declarators)
		{
			if (p_fixed_pointer_declarators.isLocked())
				return;
			if (Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (fixed_pointer_declarators.production_kind) p_fixed_pointer_declarators.kind, p_fixed_pointer_declarators))
				p_fixed_pointer_declarators.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					fixed_pointer_declarators.production_kind kind = (fixed_pointer_declarators.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case fixed_pointer_declarators.production_kind.g_fixed_pointer_declarators_1:
								// traverse syntax tree node associated with production
								// fixed-pointer-declarators: fixed-pointer-declarator

								if (Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_fixed_pointer_declarator);
								node.turn_inc ();
								Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case fixed_pointer_declarators.production_kind.g_fixed_pointer_declarators_2:
								// traverse syntax tree node associated with production
								// fixed-pointer-declarators: fixed-pointer-declarators ',' fixed-pointer-declarator Left

								if (Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_fixed_pointer_declarator);
								node.turn_inc ();
								Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (fixed_pointer_declarators.production_kind) p_fixed_pointer_declarators.kind, p_fixed_pointer_declarators);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-declarators
		//

		public void TraverseCommon (fixed_pointer_declarators p_fixed_pointer_declarators)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_fixed_pointer_declarators.kind, p_fixed_pointer_declarators))
				p_fixed_pointer_declarators.Iterate (null, (node, appData) =>
				{
					fixed_pointer_declarators.production_kind kind = (fixed_pointer_declarators.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case fixed_pointer_declarators.production_kind.g_fixed_pointer_declarators_1:
							// traverse syntax tree node associated with production
							// fixed-pointer-declarators: fixed-pointer-declarator

							TraverseCommon (node.m_fixed_pointer_declarator);
							break;
						case fixed_pointer_declarators.production_kind.g_fixed_pointer_declarators_2:
							// traverse syntax tree node associated with production
							// fixed-pointer-declarators: fixed-pointer-declarators ',' fixed-pointer-declarator Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_fixed_pointer_declarator);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_fixed_pointer_declarators.kind, p_fixed_pointer_declarators);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-pointer-declarators

		//
		// create syntax tree node associated with production
		// fixed-pointer-declarators: fixed-pointer-declarator

		//

		public fixed_pointer_declarators fixed_pointer_declarators_1 (fixed_pointer_declarator p_fixed_pointer_declarator)
		{
			fixed_pointer_declarators p_fixed_pointer_declarators_ref = new fixed_pointer_declarators(p_fixed_pointer_declarator);
			p_fixed_pointer_declarator.parent = p_fixed_pointer_declarators_ref;
			Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_pointer_declarators.production_kind.g_fixed_pointer_declarators_1, p_fixed_pointer_declarators_ref);
			return p_fixed_pointer_declarators_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-pointer-declarators: fixed-pointer-declarators ',' fixed-pointer-declarator Left

		//

		public fixed_pointer_declarators fixed_pointer_declarators_2 (fixed_pointer_declarators p_fixed_pointer_declarators, SyntaxTreeToken p_token, fixed_pointer_declarator p_fixed_pointer_declarator)
		{
			fixed_pointer_declarators p_fixed_pointer_declarators_ref = new fixed_pointer_declarators(p_fixed_pointer_declarators, p_token, p_fixed_pointer_declarator);
			p_fixed_pointer_declarators.parent = p_fixed_pointer_declarators_ref;
			p_token.parent = p_fixed_pointer_declarators_ref;
			p_fixed_pointer_declarator.parent = p_fixed_pointer_declarators_ref;
			Raise_fixed_pointer_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_pointer_declarators.production_kind.g_fixed_pointer_declarators_2, p_fixed_pointer_declarators_ref);
			return p_fixed_pointer_declarators_ref;
		}
		#endregion
	};
}
