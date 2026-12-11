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
	// class associated with syntax rule expression-list
	//

	[DataContract]
	public class	expression_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule expression-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule expression-list
		{
			g_expression_list_1 = 1,	// expression

			g_expression_list_2 = 2,	// expression-list ',' expression Left

		};
		#endregion
		#region production markers associated with the syntax rule expression-list

		// markers associated with production: expression-list -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: expression-list -> expression-list ',' expression Left

		public enum production_marker_2 : ushort
		{
			m_expression_list,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule expression-list

		// Constructor declaration(s) associated with production(s) of syntax rule expression-list

		//
		// Constructor associated with the following production(s)
		// expression-list -> expression

		//

		public expression_list (expression p_expression) : base ((uint) ProductionID._expression_list_ID, (uint) production_kind.g_expression_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		//
		// Constructor associated with the following production(s)
		// expression-list -> expression-list ',' expression Left

		//

		public expression_list (expression_list p_expression_list, SyntaxTreeToken p_token, expression p_expression) : base ((uint) ProductionID._expression_list_ID, (uint) production_kind.g_expression_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_expression_list = p_expression_list;
			children[1] = m_comma = p_token;
			children[2] = m_expression = p_expression;
		}

		public expression_list () { }

		// Copy constructor

		public expression_list (expression_list p_expression_list) : base (p_expression_list.id, p_expression_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_expression_list.appInfo;
			switch ((production_kind) p_expression_list.kind)
			{
				case production_kind.g_expression_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_expression_list.m_expression != null) ? new expression (p_expression_list.m_expression) : null) != null) m_expression.parent = this;
					break;
				case production_kind.g_expression_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_expression_list = (p_expression_list.m_expression_list != null) ? new expression_list (p_expression_list.m_expression_list) : null) != null) m_expression_list.parent = this;
					if ((children [1] = m_comma = (p_expression_list.m_comma != null) ? new SyntaxTreeToken (p_expression_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_expression = (p_expression_list.m_expression != null) ? new expression (p_expression_list.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "expression_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new expression_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_expression?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule expression-list

		// Content changing function(s) associated with production(s) of syntax rule expression-list

		//
		// Content changing function associated with following production(s)
		// expression-list -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_expression_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// expression-list -> expression-list ',' expression Left

		//

		public void change(expression_list p_expression_list, SyntaxTreeToken p_token, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_expression_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_expression_list = p_expression_list;
			children [1] = m_comma = p_token;
			children [2] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule expression-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_expression != null) && node.m_expression.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule expression-list

		//
		// emit production tree node associated with any production of syntax rule expression-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_expression_list_1:
						// emit syntax tree node associated with production
						// expression-list: expression

						s += " " + node.m_expression.Emit (depth - 1);
						break;
					case production_kind.g_expression_list_2:
						// emit syntax tree node associated with production
						// expression-list: expression-list ',' expression Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_expression.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule expression-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "expression_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_expression_list_1:
						// emit syntax tree node associated with production
						// expression-list: expression

						str += node.m_expression.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_expression_list_2:
						// emit syntax tree node associated with production
						// expression-list: expression-list ',' expression Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_expression.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule expression-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule expression-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					expression_list.production_kind kind = (expression_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case expression_list.production_kind.g_expression_list_1:
							// traverse syntax tree node associated with production
							// expression-list: expression

							node.m_expression.Visit (visitor, appData);
							break;
						case expression_list.production_kind.g_expression_list_2:
							// traverse syntax tree node associated with production
							// expression-list: expression-list ',' expression Left

							node.m_comma.Visit (visitor, appData);
							node.m_expression.Visit (visitor, appData);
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
			for (expression_list node = this; node != null; node = node.m_expression_list)
			{
				node.parent = parent;
				node.m_expression?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule expression-list
		//

		public void _init ()
		{
			m_expression = null;
			m_expression_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (expression_list p_expression_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<expression_list> stack = new Stack<expression_list> ();
			expression_list p_expression_list;
			for (p_expression_list = this; p_expression_list != null; p_expression_list = p_expression_list.m_expression_list)
				stack.Push (p_expression_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule expression-list

		// counter of all nodes associated with syntax rule expression-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule expression-list
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_expression_list")] public expression_list m_expression_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule expression-list

		// delegate function (callback) prototype associated with syntax rule expression-list
		public delegate bool expression_list_Callback (SyntaxTreeCallbackReason reason, expression_list.production_kind kind, expression_list p_expression_list);

		// event associated with syntax rule expression-list
		public event expression_list_Callback expression_list_Event;

		// event trigger associated with syntax rule expression-list
		public bool Raise_expression_list_Event (SyntaxTreeCallbackReason reason, expression_list.production_kind kind, expression_list p_expression_list)
		{
			bool? status = expression_list_Event?.Invoke (reason, kind, p_expression_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule expression-list
		//
		// traverse syntax tree node associated with any production of syntax rule expression-list
		//

		public void Traverse (expression_list p_expression_list)
		{
			if (p_expression_list.isLocked())
				return;
			if (Raise_expression_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (expression_list.production_kind) p_expression_list.kind, p_expression_list))
				p_expression_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					expression_list.production_kind kind = (expression_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_expression_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case expression_list.production_kind.g_expression_list_1:
								// traverse syntax tree node associated with production
								// expression-list: expression

								if (Raise_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_expression);
								node.turn_inc ();
								Raise_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case expression_list.production_kind.g_expression_list_2:
								// traverse syntax tree node associated with production
								// expression-list: expression-list ',' expression Left

								if (Raise_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_expression);
								node.turn_inc ();
								Raise_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_expression_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_expression_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (expression_list.production_kind) p_expression_list.kind, p_expression_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule expression-list
		//

		public void TraverseCommon (expression_list p_expression_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_expression_list.kind, p_expression_list))
				p_expression_list.Iterate (null, (node, appData) =>
				{
					expression_list.production_kind kind = (expression_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case expression_list.production_kind.g_expression_list_1:
							// traverse syntax tree node associated with production
							// expression-list: expression

							TraverseCommon (node.m_expression);
							break;
						case expression_list.production_kind.g_expression_list_2:
							// traverse syntax tree node associated with production
							// expression-list: expression-list ',' expression Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_expression);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_expression_list.kind, p_expression_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule expression-list

		//
		// create syntax tree node associated with production
		// expression-list: expression

		//

		public expression_list expression_list_1 (expression p_expression)
		{
			expression_list p_expression_list_ref = new expression_list(p_expression);
			p_expression.parent = p_expression_list_ref;
			Raise_expression_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, expression_list.production_kind.g_expression_list_1, p_expression_list_ref);
			return p_expression_list_ref;
		}

		//
		// create syntax tree node associated with production
		// expression-list: expression-list ',' expression Left

		//

		public expression_list expression_list_2 (expression_list p_expression_list, SyntaxTreeToken p_token, expression p_expression)
		{
			expression_list p_expression_list_ref = new expression_list(p_expression_list, p_token, p_expression);
			p_expression_list.parent = p_expression_list_ref;
			p_token.parent = p_expression_list_ref;
			p_expression.parent = p_expression_list_ref;
			Raise_expression_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, expression_list.production_kind.g_expression_list_2, p_expression_list_ref);
			return p_expression_list_ref;
		}
		#endregion
	};
}
