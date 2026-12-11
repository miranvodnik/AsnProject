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
	// class associated with syntax rule statement-expression-list
	//

	[DataContract]
	public class	statement_expression_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule statement-expression-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule statement-expression-list
		{
			g_statement_expression_list_1 = 1,	// statement-expression

			g_statement_expression_list_2 = 2,	// statement-expression-list ',' statement-expression Left

		};
		#endregion
		#region production markers associated with the syntax rule statement-expression-list

		// markers associated with production: statement-expression-list -> statement-expression

		public enum production_marker_1 : ushort
		{
			m_statement_expression,
			final
		};

		// markers associated with production: statement-expression-list -> statement-expression-list ',' statement-expression Left

		public enum production_marker_2 : ushort
		{
			m_statement_expression_list,
			m_statement_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule statement-expression-list

		// Constructor declaration(s) associated with production(s) of syntax rule statement-expression-list

		//
		// Constructor associated with the following production(s)
		// statement-expression-list -> statement-expression

		//

		public statement_expression_list (statement_expression p_statement_expression) : base ((uint) ProductionID._statement_expression_list_ID, (uint) production_kind.g_statement_expression_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_statement_expression = p_statement_expression;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression-list -> statement-expression-list ',' statement-expression Left

		//

		public statement_expression_list (statement_expression_list p_statement_expression_list, SyntaxTreeToken p_token, statement_expression p_statement_expression) : base ((uint) ProductionID._statement_expression_list_ID, (uint) production_kind.g_statement_expression_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_statement_expression_list = p_statement_expression_list;
			children[1] = m_comma = p_token;
			children[2] = m_statement_expression = p_statement_expression;
		}

		public statement_expression_list () { }

		// Copy constructor

		public statement_expression_list (statement_expression_list p_statement_expression_list) : base (p_statement_expression_list.id, p_statement_expression_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_statement_expression_list.appInfo;
			switch ((production_kind) p_statement_expression_list.kind)
			{
				case production_kind.g_statement_expression_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_statement_expression = (p_statement_expression_list.m_statement_expression != null) ? new statement_expression (p_statement_expression_list.m_statement_expression) : null) != null) m_statement_expression.parent = this;
					break;
				case production_kind.g_statement_expression_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_statement_expression_list = (p_statement_expression_list.m_statement_expression_list != null) ? new statement_expression_list (p_statement_expression_list.m_statement_expression_list) : null) != null) m_statement_expression_list.parent = this;
					if ((children [1] = m_comma = (p_statement_expression_list.m_comma != null) ? new SyntaxTreeToken (p_statement_expression_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_statement_expression = (p_statement_expression_list.m_statement_expression != null) ? new statement_expression (p_statement_expression_list.m_statement_expression) : null) != null) m_statement_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "statement_expression_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new statement_expression_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_statement_expression?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule statement-expression-list

		// Content changing function(s) associated with production(s) of syntax rule statement-expression-list

		//
		// Content changing function associated with following production(s)
		// statement-expression-list -> statement-expression

		//

		public void change(statement_expression p_statement_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_statement_expression = p_statement_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression-list -> statement-expression-list ',' statement-expression Left

		//

		public void change(statement_expression_list p_statement_expression_list, SyntaxTreeToken p_token, statement_expression p_statement_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_statement_expression_list = p_statement_expression_list;
			children [1] = m_comma = p_token;
			children [2] = m_statement_expression = p_statement_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule statement-expression-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_statement_expression != null) && node.m_statement_expression.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule statement-expression-list

		//
		// emit production tree node associated with any production of syntax rule statement-expression-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_statement_expression_list_1:
						// emit syntax tree node associated with production
						// statement-expression-list: statement-expression

						s += " " + node.m_statement_expression.Emit (depth - 1);
						break;
					case production_kind.g_statement_expression_list_2:
						// emit syntax tree node associated with production
						// statement-expression-list: statement-expression-list ',' statement-expression Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_statement_expression.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule statement-expression-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "statement_expression_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_statement_expression_list_1:
						// emit syntax tree node associated with production
						// statement-expression-list: statement-expression

						str += node.m_statement_expression.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_statement_expression_list_2:
						// emit syntax tree node associated with production
						// statement-expression-list: statement-expression-list ',' statement-expression Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_statement_expression.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule statement-expression-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule statement-expression-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					statement_expression_list.production_kind kind = (statement_expression_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case statement_expression_list.production_kind.g_statement_expression_list_1:
							// traverse syntax tree node associated with production
							// statement-expression-list: statement-expression

							node.m_statement_expression.Visit (visitor, appData);
							break;
						case statement_expression_list.production_kind.g_statement_expression_list_2:
							// traverse syntax tree node associated with production
							// statement-expression-list: statement-expression-list ',' statement-expression Left

							node.m_comma.Visit (visitor, appData);
							node.m_statement_expression.Visit (visitor, appData);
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
			for (statement_expression_list node = this; node != null; node = node.m_statement_expression_list)
			{
				node.parent = parent;
				node.m_statement_expression?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule statement-expression-list
		//

		public void _init ()
		{
			m_statement_expression = null;
			m_statement_expression_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (statement_expression_list p_statement_expression_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<statement_expression_list> stack = new Stack<statement_expression_list> ();
			statement_expression_list p_statement_expression_list;
			for (p_statement_expression_list = this; p_statement_expression_list != null; p_statement_expression_list = p_statement_expression_list.m_statement_expression_list)
				stack.Push (p_statement_expression_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule statement-expression-list

		// counter of all nodes associated with syntax rule statement-expression-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule statement-expression-list
		[DataMember (Name = "m_statement_expression")] public statement_expression m_statement_expression { get; private set; }
		[DataMember (Name = "m_statement_expression_list")] public statement_expression_list m_statement_expression_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule statement-expression-list

		// delegate function (callback) prototype associated with syntax rule statement-expression-list
		public delegate bool statement_expression_list_Callback (SyntaxTreeCallbackReason reason, statement_expression_list.production_kind kind, statement_expression_list p_statement_expression_list);

		// event associated with syntax rule statement-expression-list
		public event statement_expression_list_Callback statement_expression_list_Event;

		// event trigger associated with syntax rule statement-expression-list
		public bool Raise_statement_expression_list_Event (SyntaxTreeCallbackReason reason, statement_expression_list.production_kind kind, statement_expression_list p_statement_expression_list)
		{
			bool? status = statement_expression_list_Event?.Invoke (reason, kind, p_statement_expression_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule statement-expression-list
		//
		// traverse syntax tree node associated with any production of syntax rule statement-expression-list
		//

		public void Traverse (statement_expression_list p_statement_expression_list)
		{
			if (p_statement_expression_list.isLocked())
				return;
			if (Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (statement_expression_list.production_kind) p_statement_expression_list.kind, p_statement_expression_list))
				p_statement_expression_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					statement_expression_list.production_kind kind = (statement_expression_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case statement_expression_list.production_kind.g_statement_expression_list_1:
								// traverse syntax tree node associated with production
								// statement-expression-list: statement-expression

								if (Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_statement_expression);
								node.turn_inc ();
								Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case statement_expression_list.production_kind.g_statement_expression_list_2:
								// traverse syntax tree node associated with production
								// statement-expression-list: statement-expression-list ',' statement-expression Left

								if (Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_statement_expression);
								node.turn_inc ();
								Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (statement_expression_list.production_kind) p_statement_expression_list.kind, p_statement_expression_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule statement-expression-list
		//

		public void TraverseCommon (statement_expression_list p_statement_expression_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_statement_expression_list.kind, p_statement_expression_list))
				p_statement_expression_list.Iterate (null, (node, appData) =>
				{
					statement_expression_list.production_kind kind = (statement_expression_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case statement_expression_list.production_kind.g_statement_expression_list_1:
							// traverse syntax tree node associated with production
							// statement-expression-list: statement-expression

							TraverseCommon (node.m_statement_expression);
							break;
						case statement_expression_list.production_kind.g_statement_expression_list_2:
							// traverse syntax tree node associated with production
							// statement-expression-list: statement-expression-list ',' statement-expression Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_statement_expression);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_statement_expression_list.kind, p_statement_expression_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule statement-expression-list

		//
		// create syntax tree node associated with production
		// statement-expression-list: statement-expression

		//

		public statement_expression_list statement_expression_list_1 (statement_expression p_statement_expression)
		{
			statement_expression_list p_statement_expression_list_ref = new statement_expression_list(p_statement_expression);
			p_statement_expression.parent = p_statement_expression_list_ref;
			Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression_list.production_kind.g_statement_expression_list_1, p_statement_expression_list_ref);
			return p_statement_expression_list_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression-list: statement-expression-list ',' statement-expression Left

		//

		public statement_expression_list statement_expression_list_2 (statement_expression_list p_statement_expression_list, SyntaxTreeToken p_token, statement_expression p_statement_expression)
		{
			statement_expression_list p_statement_expression_list_ref = new statement_expression_list(p_statement_expression_list, p_token, p_statement_expression);
			p_statement_expression_list.parent = p_statement_expression_list_ref;
			p_token.parent = p_statement_expression_list_ref;
			p_statement_expression.parent = p_statement_expression_list_ref;
			Raise_statement_expression_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression_list.production_kind.g_statement_expression_list_2, p_statement_expression_list_ref);
			return p_statement_expression_list_ref;
		}
		#endregion
	};
}
