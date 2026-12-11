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
	// class associated with syntax rule variable-declarators
	//

	[DataContract]
	public class	variable_declarators : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variable-declarators
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variable-declarators
		{
			g_variable_declarators_1 = 1,	// variable-declarator

			g_variable_declarators_2 = 2,	// variable-declarators ',' variable-declarator Left

		};
		#endregion
		#region production markers associated with the syntax rule variable-declarators

		// markers associated with production: variable-declarators -> variable-declarator

		public enum production_marker_1 : ushort
		{
			m_variable_declarator,
			final
		};

		// markers associated with production: variable-declarators -> variable-declarators ',' variable-declarator Left

		public enum production_marker_2 : ushort
		{
			m_variable_declarators,
			m_variable_declarator,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variable-declarators

		// Constructor declaration(s) associated with production(s) of syntax rule variable-declarators

		//
		// Constructor associated with the following production(s)
		// variable-declarators -> variable-declarator

		//

		public variable_declarators (variable_declarator p_variable_declarator) : base ((uint) ProductionID._variable_declarators_ID, (uint) production_kind.g_variable_declarators_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_variable_declarator = p_variable_declarator;
		}

		//
		// Constructor associated with the following production(s)
		// variable-declarators -> variable-declarators ',' variable-declarator Left

		//

		public variable_declarators (variable_declarators p_variable_declarators, SyntaxTreeToken p_token, variable_declarator p_variable_declarator) : base ((uint) ProductionID._variable_declarators_ID, (uint) production_kind.g_variable_declarators_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_variable_declarators = p_variable_declarators;
			children[1] = m_comma = p_token;
			children[2] = m_variable_declarator = p_variable_declarator;
		}

		public variable_declarators () { }

		// Copy constructor

		public variable_declarators (variable_declarators p_variable_declarators) : base (p_variable_declarators.id, p_variable_declarators.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variable_declarators.appInfo;
			switch ((production_kind) p_variable_declarators.kind)
			{
				case production_kind.g_variable_declarators_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_variable_declarator = (p_variable_declarators.m_variable_declarator != null) ? new variable_declarator (p_variable_declarators.m_variable_declarator) : null) != null) m_variable_declarator.parent = this;
					break;
				case production_kind.g_variable_declarators_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_variable_declarators = (p_variable_declarators.m_variable_declarators != null) ? new variable_declarators (p_variable_declarators.m_variable_declarators) : null) != null) m_variable_declarators.parent = this;
					if ((children [1] = m_comma = (p_variable_declarators.m_comma != null) ? new SyntaxTreeToken (p_variable_declarators.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_variable_declarator = (p_variable_declarators.m_variable_declarator != null) ? new variable_declarator (p_variable_declarators.m_variable_declarator) : null) != null) m_variable_declarator.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variable_declarators" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variable_declarators (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_variable_declarator?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variable-declarators

		// Content changing function(s) associated with production(s) of syntax rule variable-declarators

		//
		// Content changing function associated with following production(s)
		// variable-declarators -> variable-declarator

		//

		public void change(variable_declarator p_variable_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_declarators_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_variable_declarator = p_variable_declarator;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// variable-declarators -> variable-declarators ',' variable-declarator Left

		//

		public void change(variable_declarators p_variable_declarators, SyntaxTreeToken p_token, variable_declarator p_variable_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_declarators_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_variable_declarators = p_variable_declarators;
			children [1] = m_comma = p_token;
			children [2] = m_variable_declarator = p_variable_declarator;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variable-declarators
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_variable_declarator != null) && node.m_variable_declarator.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variable-declarators

		//
		// emit production tree node associated with any production of syntax rule variable-declarators
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_variable_declarators_1:
						// emit syntax tree node associated with production
						// variable-declarators: variable-declarator

						s += " " + node.m_variable_declarator.Emit (depth - 1);
						break;
					case production_kind.g_variable_declarators_2:
						// emit syntax tree node associated with production
						// variable-declarators: variable-declarators ',' variable-declarator Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_variable_declarator.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variable-declarators
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "variable_declarators (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_variable_declarators_1:
						// emit syntax tree node associated with production
						// variable-declarators: variable-declarator

						str += node.m_variable_declarator.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_variable_declarators_2:
						// emit syntax tree node associated with production
						// variable-declarators: variable-declarators ',' variable-declarator Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_variable_declarator.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variable-declarators

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variable-declarators with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					variable_declarators.production_kind kind = (variable_declarators.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case variable_declarators.production_kind.g_variable_declarators_1:
							// traverse syntax tree node associated with production
							// variable-declarators: variable-declarator

							node.m_variable_declarator.Visit (visitor, appData);
							break;
						case variable_declarators.production_kind.g_variable_declarators_2:
							// traverse syntax tree node associated with production
							// variable-declarators: variable-declarators ',' variable-declarator Left

							node.m_comma.Visit (visitor, appData);
							node.m_variable_declarator.Visit (visitor, appData);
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
			for (variable_declarators node = this; node != null; node = node.m_variable_declarators)
			{
				node.parent = parent;
				node.m_variable_declarator?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule variable-declarators
		//

		public void _init ()
		{
			m_variable_declarator = null;
			m_variable_declarators = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (variable_declarators p_variable_declarators, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<variable_declarators> stack = new Stack<variable_declarators> ();
			variable_declarators p_variable_declarators;
			for (p_variable_declarators = this; p_variable_declarators != null; p_variable_declarators = p_variable_declarators.m_variable_declarators)
				stack.Push (p_variable_declarators);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variable-declarators

		// counter of all nodes associated with syntax rule variable-declarators
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variable-declarators
		[DataMember (Name = "m_variable_declarator")] public variable_declarator m_variable_declarator { get; private set; }
		[DataMember (Name = "m_variable_declarators")] public variable_declarators m_variable_declarators { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variable-declarators

		// delegate function (callback) prototype associated with syntax rule variable-declarators
		public delegate bool variable_declarators_Callback (SyntaxTreeCallbackReason reason, variable_declarators.production_kind kind, variable_declarators p_variable_declarators);

		// event associated with syntax rule variable-declarators
		public event variable_declarators_Callback variable_declarators_Event;

		// event trigger associated with syntax rule variable-declarators
		public bool Raise_variable_declarators_Event (SyntaxTreeCallbackReason reason, variable_declarators.production_kind kind, variable_declarators p_variable_declarators)
		{
			bool? status = variable_declarators_Event?.Invoke (reason, kind, p_variable_declarators);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variable-declarators
		//
		// traverse syntax tree node associated with any production of syntax rule variable-declarators
		//

		public void Traverse (variable_declarators p_variable_declarators)
		{
			if (p_variable_declarators.isLocked())
				return;
			if (Raise_variable_declarators_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (variable_declarators.production_kind) p_variable_declarators.kind, p_variable_declarators))
				p_variable_declarators.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					variable_declarators.production_kind kind = (variable_declarators.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case variable_declarators.production_kind.g_variable_declarators_1:
								// traverse syntax tree node associated with production
								// variable-declarators: variable-declarator

								if (Raise_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_variable_declarator);
								node.turn_inc ();
								Raise_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case variable_declarators.production_kind.g_variable_declarators_2:
								// traverse syntax tree node associated with production
								// variable-declarators: variable-declarators ',' variable-declarator Left

								if (Raise_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_variable_declarator);
								node.turn_inc ();
								Raise_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_variable_declarators_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (variable_declarators.production_kind) p_variable_declarators.kind, p_variable_declarators);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variable-declarators
		//

		public void TraverseCommon (variable_declarators p_variable_declarators)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_variable_declarators.kind, p_variable_declarators))
				p_variable_declarators.Iterate (null, (node, appData) =>
				{
					variable_declarators.production_kind kind = (variable_declarators.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case variable_declarators.production_kind.g_variable_declarators_1:
							// traverse syntax tree node associated with production
							// variable-declarators: variable-declarator

							TraverseCommon (node.m_variable_declarator);
							break;
						case variable_declarators.production_kind.g_variable_declarators_2:
							// traverse syntax tree node associated with production
							// variable-declarators: variable-declarators ',' variable-declarator Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_variable_declarator);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_variable_declarators.kind, p_variable_declarators);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variable-declarators

		//
		// create syntax tree node associated with production
		// variable-declarators: variable-declarator

		//

		public variable_declarators variable_declarators_1 (variable_declarator p_variable_declarator)
		{
			variable_declarators p_variable_declarators_ref = new variable_declarators(p_variable_declarator);
			p_variable_declarator.parent = p_variable_declarators_ref;
			Raise_variable_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_declarators.production_kind.g_variable_declarators_1, p_variable_declarators_ref);
			return p_variable_declarators_ref;
		}

		//
		// create syntax tree node associated with production
		// variable-declarators: variable-declarators ',' variable-declarator Left

		//

		public variable_declarators variable_declarators_2 (variable_declarators p_variable_declarators, SyntaxTreeToken p_token, variable_declarator p_variable_declarator)
		{
			variable_declarators p_variable_declarators_ref = new variable_declarators(p_variable_declarators, p_token, p_variable_declarator);
			p_variable_declarators.parent = p_variable_declarators_ref;
			p_token.parent = p_variable_declarators_ref;
			p_variable_declarator.parent = p_variable_declarators_ref;
			Raise_variable_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_declarators.production_kind.g_variable_declarators_2, p_variable_declarators_ref);
			return p_variable_declarators_ref;
		}
		#endregion
	};
}
