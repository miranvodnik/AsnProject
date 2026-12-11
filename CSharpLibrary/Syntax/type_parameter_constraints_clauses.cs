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
	// class associated with syntax rule type-parameter-constraints-clauses
	//

	[DataContract]
	public class	type_parameter_constraints_clauses : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-parameter-constraints-clauses
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-parameter-constraints-clauses
		{
			g_type_parameter_constraints_clauses_1 = 1,	// type-parameter-constraints-clause

			g_type_parameter_constraints_clauses_2 = 2,	// type-parameter-constraints-clauses type-parameter-constraints-clause

		};
		#endregion
		#region production markers associated with the syntax rule type-parameter-constraints-clauses

		// markers associated with production: type-parameter-constraints-clauses -> type-parameter-constraints-clause

		public enum production_marker_1 : ushort
		{
			m_type_parameter_constraints_clause,
			final
		};

		// markers associated with production: type-parameter-constraints-clauses -> type-parameter-constraints-clauses type-parameter-constraints-clause

		public enum production_marker_2 : ushort
		{
			m_type_parameter_constraints_clauses,
			m_type_parameter_constraints_clause,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-parameter-constraints-clauses

		// Constructor declaration(s) associated with production(s) of syntax rule type-parameter-constraints-clauses

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints-clauses -> type-parameter-constraints-clause

		//

		public type_parameter_constraints_clauses (type_parameter_constraints_clause p_type_parameter_constraints_clause) : base ((uint) ProductionID._type_parameter_constraints_clauses_ID, (uint) production_kind.g_type_parameter_constraints_clauses_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_parameter_constraints_clause = p_type_parameter_constraints_clause;
		}

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints-clauses -> type-parameter-constraints-clauses type-parameter-constraints-clause

		//

		public type_parameter_constraints_clauses (type_parameter_constraints_clauses p_type_parameter_constraints_clauses, type_parameter_constraints_clause p_type_parameter_constraints_clause) : base ((uint) ProductionID._type_parameter_constraints_clauses_ID, (uint) production_kind.g_type_parameter_constraints_clauses_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_type_parameter_constraints_clauses = p_type_parameter_constraints_clauses;
			children[1] = m_type_parameter_constraints_clause = p_type_parameter_constraints_clause;
		}

		public type_parameter_constraints_clauses () { }

		// Copy constructor

		public type_parameter_constraints_clauses (type_parameter_constraints_clauses p_type_parameter_constraints_clauses) : base (p_type_parameter_constraints_clauses.id, p_type_parameter_constraints_clauses.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_parameter_constraints_clauses.appInfo;
			switch ((production_kind) p_type_parameter_constraints_clauses.kind)
			{
				case production_kind.g_type_parameter_constraints_clauses_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_parameter_constraints_clause = (p_type_parameter_constraints_clauses.m_type_parameter_constraints_clause != null) ? new type_parameter_constraints_clause (p_type_parameter_constraints_clauses.m_type_parameter_constraints_clause) : null) != null) m_type_parameter_constraints_clause.parent = this;
					break;
				case production_kind.g_type_parameter_constraints_clauses_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_type_parameter_constraints_clauses = (p_type_parameter_constraints_clauses.m_type_parameter_constraints_clauses != null) ? new type_parameter_constraints_clauses (p_type_parameter_constraints_clauses.m_type_parameter_constraints_clauses) : null) != null) m_type_parameter_constraints_clauses.parent = this;
					if ((children [1] = m_type_parameter_constraints_clause = (p_type_parameter_constraints_clauses.m_type_parameter_constraints_clause != null) ? new type_parameter_constraints_clause (p_type_parameter_constraints_clauses.m_type_parameter_constraints_clause) : null) != null) m_type_parameter_constraints_clause.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_parameter_constraints_clauses" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_parameter_constraints_clauses (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_type_parameter_constraints_clause?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-parameter-constraints-clauses

		// Content changing function(s) associated with production(s) of syntax rule type-parameter-constraints-clauses

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints-clauses -> type-parameter-constraints-clause

		//

		public void change(type_parameter_constraints_clause p_type_parameter_constraints_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_clauses_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_parameter_constraints_clause = p_type_parameter_constraints_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints-clauses -> type-parameter-constraints-clauses type-parameter-constraints-clause

		//

		public void change(type_parameter_constraints_clauses p_type_parameter_constraints_clauses, type_parameter_constraints_clause p_type_parameter_constraints_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_clauses_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_type_parameter_constraints_clauses = p_type_parameter_constraints_clauses;
			children [1] = m_type_parameter_constraints_clause = p_type_parameter_constraints_clause;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-parameter-constraints-clauses
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_type_parameter_constraints_clause != null) && node.m_type_parameter_constraints_clause.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-parameter-constraints-clauses

		//
		// emit production tree node associated with any production of syntax rule type-parameter-constraints-clauses
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_type_parameter_constraints_clauses_1:
						// emit syntax tree node associated with production
						// type-parameter-constraints-clauses: type-parameter-constraints-clause

						s += " " + node.m_type_parameter_constraints_clause.Emit (depth - 1);
						break;
					case production_kind.g_type_parameter_constraints_clauses_2:
						// emit syntax tree node associated with production
						// type-parameter-constraints-clauses: type-parameter-constraints-clauses type-parameter-constraints-clause

						s += " " + node.m_type_parameter_constraints_clause.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-parameter-constraints-clauses
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "type_parameter_constraints_clauses (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_type_parameter_constraints_clauses_1:
						// emit syntax tree node associated with production
						// type-parameter-constraints-clauses: type-parameter-constraints-clause

						str += node.m_type_parameter_constraints_clause.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_type_parameter_constraints_clauses_2:
						// emit syntax tree node associated with production
						// type-parameter-constraints-clauses: type-parameter-constraints-clauses type-parameter-constraints-clause

						str += ' ';
						str += node.m_type_parameter_constraints_clause.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-parameter-constraints-clauses

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clauses with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					type_parameter_constraints_clauses.production_kind kind = (type_parameter_constraints_clauses.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case type_parameter_constraints_clauses.production_kind.g_type_parameter_constraints_clauses_1:
							// traverse syntax tree node associated with production
							// type-parameter-constraints-clauses: type-parameter-constraints-clause

							node.m_type_parameter_constraints_clause.Visit (visitor, appData);
							break;
						case type_parameter_constraints_clauses.production_kind.g_type_parameter_constraints_clauses_2:
							// traverse syntax tree node associated with production
							// type-parameter-constraints-clauses: type-parameter-constraints-clauses type-parameter-constraints-clause

							node.m_type_parameter_constraints_clause.Visit (visitor, appData);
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
			for (type_parameter_constraints_clauses node = this; node != null; node = node.m_type_parameter_constraints_clauses)
			{
				node.parent = parent;
				node.m_type_parameter_constraints_clause?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule type-parameter-constraints-clauses
		//

		public void _init ()
		{
			m_type_parameter_constraints_clause = null;
			m_type_parameter_constraints_clauses = null;
		}

		public delegate object IteratorDelegate (type_parameter_constraints_clauses p_type_parameter_constraints_clauses, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<type_parameter_constraints_clauses> stack = new Stack<type_parameter_constraints_clauses> ();
			type_parameter_constraints_clauses p_type_parameter_constraints_clauses;
			for (p_type_parameter_constraints_clauses = this; p_type_parameter_constraints_clauses != null; p_type_parameter_constraints_clauses = p_type_parameter_constraints_clauses.m_type_parameter_constraints_clauses)
				stack.Push (p_type_parameter_constraints_clauses);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-parameter-constraints-clauses

		// counter of all nodes associated with syntax rule type-parameter-constraints-clauses
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-parameter-constraints-clauses
		[DataMember (Name = "m_type_parameter_constraints_clause")] public type_parameter_constraints_clause m_type_parameter_constraints_clause { get; private set; }
		[DataMember (Name = "m_type_parameter_constraints_clauses")] public type_parameter_constraints_clauses m_type_parameter_constraints_clauses { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-parameter-constraints-clauses

		// delegate function (callback) prototype associated with syntax rule type-parameter-constraints-clauses
		public delegate bool type_parameter_constraints_clauses_Callback (SyntaxTreeCallbackReason reason, type_parameter_constraints_clauses.production_kind kind, type_parameter_constraints_clauses p_type_parameter_constraints_clauses);

		// event associated with syntax rule type-parameter-constraints-clauses
		public event type_parameter_constraints_clauses_Callback type_parameter_constraints_clauses_Event;

		// event trigger associated with syntax rule type-parameter-constraints-clauses
		public bool Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason reason, type_parameter_constraints_clauses.production_kind kind, type_parameter_constraints_clauses p_type_parameter_constraints_clauses)
		{
			bool? status = type_parameter_constraints_clauses_Event?.Invoke (reason, kind, p_type_parameter_constraints_clauses);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-parameter-constraints-clauses
		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clauses
		//

		public void Traverse (type_parameter_constraints_clauses p_type_parameter_constraints_clauses)
		{
			if (p_type_parameter_constraints_clauses.isLocked())
				return;
			if (Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (type_parameter_constraints_clauses.production_kind) p_type_parameter_constraints_clauses.kind, p_type_parameter_constraints_clauses))
				p_type_parameter_constraints_clauses.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					type_parameter_constraints_clauses.production_kind kind = (type_parameter_constraints_clauses.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case type_parameter_constraints_clauses.production_kind.g_type_parameter_constraints_clauses_1:
								// traverse syntax tree node associated with production
								// type-parameter-constraints-clauses: type-parameter-constraints-clause

								if (Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_type_parameter_constraints_clause);
								node.turn_inc ();
								Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case type_parameter_constraints_clauses.production_kind.g_type_parameter_constraints_clauses_2:
								// traverse syntax tree node associated with production
								// type-parameter-constraints-clauses: type-parameter-constraints-clauses type-parameter-constraints-clause

								if (Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_type_parameter_constraints_clause);
								node.turn_inc ();
								Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (type_parameter_constraints_clauses.production_kind) p_type_parameter_constraints_clauses.kind, p_type_parameter_constraints_clauses);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clauses
		//

		public void TraverseCommon (type_parameter_constraints_clauses p_type_parameter_constraints_clauses)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_type_parameter_constraints_clauses.kind, p_type_parameter_constraints_clauses))
				p_type_parameter_constraints_clauses.Iterate (null, (node, appData) =>
				{
					type_parameter_constraints_clauses.production_kind kind = (type_parameter_constraints_clauses.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case type_parameter_constraints_clauses.production_kind.g_type_parameter_constraints_clauses_1:
							// traverse syntax tree node associated with production
							// type-parameter-constraints-clauses: type-parameter-constraints-clause

							TraverseCommon (node.m_type_parameter_constraints_clause);
							break;
						case type_parameter_constraints_clauses.production_kind.g_type_parameter_constraints_clauses_2:
							// traverse syntax tree node associated with production
							// type-parameter-constraints-clauses: type-parameter-constraints-clauses type-parameter-constraints-clause

							TraverseCommon (node.m_type_parameter_constraints_clause);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_type_parameter_constraints_clauses.kind, p_type_parameter_constraints_clauses);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-parameter-constraints-clauses

		//
		// create syntax tree node associated with production
		// type-parameter-constraints-clauses: type-parameter-constraints-clause

		//

		public type_parameter_constraints_clauses type_parameter_constraints_clauses_1 (type_parameter_constraints_clause p_type_parameter_constraints_clause)
		{
			type_parameter_constraints_clauses p_type_parameter_constraints_clauses_ref = new type_parameter_constraints_clauses(p_type_parameter_constraints_clause);
			p_type_parameter_constraints_clause.parent = p_type_parameter_constraints_clauses_ref;
			Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints_clauses.production_kind.g_type_parameter_constraints_clauses_1, p_type_parameter_constraints_clauses_ref);
			return p_type_parameter_constraints_clauses_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameter-constraints-clauses: type-parameter-constraints-clauses type-parameter-constraints-clause

		//

		public type_parameter_constraints_clauses type_parameter_constraints_clauses_2 (type_parameter_constraints_clauses p_type_parameter_constraints_clauses, type_parameter_constraints_clause p_type_parameter_constraints_clause)
		{
			type_parameter_constraints_clauses p_type_parameter_constraints_clauses_ref = new type_parameter_constraints_clauses(p_type_parameter_constraints_clauses, p_type_parameter_constraints_clause);
			p_type_parameter_constraints_clauses.parent = p_type_parameter_constraints_clauses_ref;
			p_type_parameter_constraints_clause.parent = p_type_parameter_constraints_clauses_ref;
			Raise_type_parameter_constraints_clauses_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints_clauses.production_kind.g_type_parameter_constraints_clauses_2, p_type_parameter_constraints_clauses_ref);
			return p_type_parameter_constraints_clauses_ref;
		}
		#endregion
	};
}
