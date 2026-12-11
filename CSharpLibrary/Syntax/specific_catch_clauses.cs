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
	// class associated with syntax rule specific-catch-clauses
	//

	[DataContract]
	public class	specific_catch_clauses : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule specific-catch-clauses
		public enum production_kind : ushort	// enumerated production(s) of syntax rule specific-catch-clauses
		{
			g_specific_catch_clauses_1 = 1,	// specific-catch-clause

			g_specific_catch_clauses_2 = 2,	// specific-catch-clauses specific-catch-clause

		};
		#endregion
		#region production markers associated with the syntax rule specific-catch-clauses

		// markers associated with production: specific-catch-clauses -> specific-catch-clause

		public enum production_marker_1 : ushort
		{
			m_specific_catch_clause,
			final
		};

		// markers associated with production: specific-catch-clauses -> specific-catch-clauses specific-catch-clause

		public enum production_marker_2 : ushort
		{
			m_specific_catch_clauses,
			m_specific_catch_clause,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule specific-catch-clauses

		// Constructor declaration(s) associated with production(s) of syntax rule specific-catch-clauses

		//
		// Constructor associated with the following production(s)
		// specific-catch-clauses -> specific-catch-clause

		//

		public specific_catch_clauses (specific_catch_clause p_specific_catch_clause) : base ((uint) ProductionID._specific_catch_clauses_ID, (uint) production_kind.g_specific_catch_clauses_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_specific_catch_clause = p_specific_catch_clause;
		}

		//
		// Constructor associated with the following production(s)
		// specific-catch-clauses -> specific-catch-clauses specific-catch-clause

		//

		public specific_catch_clauses (specific_catch_clauses p_specific_catch_clauses, specific_catch_clause p_specific_catch_clause) : base ((uint) ProductionID._specific_catch_clauses_ID, (uint) production_kind.g_specific_catch_clauses_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_specific_catch_clauses = p_specific_catch_clauses;
			children[1] = m_specific_catch_clause = p_specific_catch_clause;
		}

		public specific_catch_clauses () { }

		// Copy constructor

		public specific_catch_clauses (specific_catch_clauses p_specific_catch_clauses) : base (p_specific_catch_clauses.id, p_specific_catch_clauses.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_specific_catch_clauses.appInfo;
			switch ((production_kind) p_specific_catch_clauses.kind)
			{
				case production_kind.g_specific_catch_clauses_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_specific_catch_clause = (p_specific_catch_clauses.m_specific_catch_clause != null) ? new specific_catch_clause (p_specific_catch_clauses.m_specific_catch_clause) : null) != null) m_specific_catch_clause.parent = this;
					break;
				case production_kind.g_specific_catch_clauses_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_specific_catch_clauses = (p_specific_catch_clauses.m_specific_catch_clauses != null) ? new specific_catch_clauses (p_specific_catch_clauses.m_specific_catch_clauses) : null) != null) m_specific_catch_clauses.parent = this;
					if ((children [1] = m_specific_catch_clause = (p_specific_catch_clauses.m_specific_catch_clause != null) ? new specific_catch_clause (p_specific_catch_clauses.m_specific_catch_clause) : null) != null) m_specific_catch_clause.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "specific_catch_clauses" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new specific_catch_clauses (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_specific_catch_clause?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule specific-catch-clauses

		// Content changing function(s) associated with production(s) of syntax rule specific-catch-clauses

		//
		// Content changing function associated with following production(s)
		// specific-catch-clauses -> specific-catch-clause

		//

		public void change(specific_catch_clause p_specific_catch_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_specific_catch_clauses_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_specific_catch_clause = p_specific_catch_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// specific-catch-clauses -> specific-catch-clauses specific-catch-clause

		//

		public void change(specific_catch_clauses p_specific_catch_clauses, specific_catch_clause p_specific_catch_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_specific_catch_clauses_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_specific_catch_clauses = p_specific_catch_clauses;
			children [1] = m_specific_catch_clause = p_specific_catch_clause;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule specific-catch-clauses
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_specific_catch_clause != null) && node.m_specific_catch_clause.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule specific-catch-clauses

		//
		// emit production tree node associated with any production of syntax rule specific-catch-clauses
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_specific_catch_clauses_1:
						// emit syntax tree node associated with production
						// specific-catch-clauses: specific-catch-clause

						s += " " + node.m_specific_catch_clause.Emit (depth - 1);
						break;
					case production_kind.g_specific_catch_clauses_2:
						// emit syntax tree node associated with production
						// specific-catch-clauses: specific-catch-clauses specific-catch-clause

						s += " " + node.m_specific_catch_clause.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule specific-catch-clauses
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "specific_catch_clauses (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_specific_catch_clauses_1:
						// emit syntax tree node associated with production
						// specific-catch-clauses: specific-catch-clause

						str += node.m_specific_catch_clause.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_specific_catch_clauses_2:
						// emit syntax tree node associated with production
						// specific-catch-clauses: specific-catch-clauses specific-catch-clause

						str += ' ';
						str += node.m_specific_catch_clause.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule specific-catch-clauses

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clauses with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					specific_catch_clauses.production_kind kind = (specific_catch_clauses.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case specific_catch_clauses.production_kind.g_specific_catch_clauses_1:
							// traverse syntax tree node associated with production
							// specific-catch-clauses: specific-catch-clause

							node.m_specific_catch_clause.Visit (visitor, appData);
							break;
						case specific_catch_clauses.production_kind.g_specific_catch_clauses_2:
							// traverse syntax tree node associated with production
							// specific-catch-clauses: specific-catch-clauses specific-catch-clause

							node.m_specific_catch_clause.Visit (visitor, appData);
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
			for (specific_catch_clauses node = this; node != null; node = node.m_specific_catch_clauses)
			{
				node.parent = parent;
				node.m_specific_catch_clause?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule specific-catch-clauses
		//

		public void _init ()
		{
			m_specific_catch_clause = null;
			m_specific_catch_clauses = null;
		}

		public delegate object IteratorDelegate (specific_catch_clauses p_specific_catch_clauses, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<specific_catch_clauses> stack = new Stack<specific_catch_clauses> ();
			specific_catch_clauses p_specific_catch_clauses;
			for (p_specific_catch_clauses = this; p_specific_catch_clauses != null; p_specific_catch_clauses = p_specific_catch_clauses.m_specific_catch_clauses)
				stack.Push (p_specific_catch_clauses);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule specific-catch-clauses

		// counter of all nodes associated with syntax rule specific-catch-clauses
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule specific-catch-clauses
		[DataMember (Name = "m_specific_catch_clause")] public specific_catch_clause m_specific_catch_clause { get; private set; }
		[DataMember (Name = "m_specific_catch_clauses")] public specific_catch_clauses m_specific_catch_clauses { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule specific-catch-clauses

		// delegate function (callback) prototype associated with syntax rule specific-catch-clauses
		public delegate bool specific_catch_clauses_Callback (SyntaxTreeCallbackReason reason, specific_catch_clauses.production_kind kind, specific_catch_clauses p_specific_catch_clauses);

		// event associated with syntax rule specific-catch-clauses
		public event specific_catch_clauses_Callback specific_catch_clauses_Event;

		// event trigger associated with syntax rule specific-catch-clauses
		public bool Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason reason, specific_catch_clauses.production_kind kind, specific_catch_clauses p_specific_catch_clauses)
		{
			bool? status = specific_catch_clauses_Event?.Invoke (reason, kind, p_specific_catch_clauses);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule specific-catch-clauses
		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clauses
		//

		public void Traverse (specific_catch_clauses p_specific_catch_clauses)
		{
			if (p_specific_catch_clauses.isLocked())
				return;
			if (Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (specific_catch_clauses.production_kind) p_specific_catch_clauses.kind, p_specific_catch_clauses))
				p_specific_catch_clauses.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					specific_catch_clauses.production_kind kind = (specific_catch_clauses.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case specific_catch_clauses.production_kind.g_specific_catch_clauses_1:
								// traverse syntax tree node associated with production
								// specific-catch-clauses: specific-catch-clause

								if (Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_specific_catch_clause);
								node.turn_inc ();
								Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case specific_catch_clauses.production_kind.g_specific_catch_clauses_2:
								// traverse syntax tree node associated with production
								// specific-catch-clauses: specific-catch-clauses specific-catch-clause

								if (Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_specific_catch_clause);
								node.turn_inc ();
								Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (specific_catch_clauses.production_kind) p_specific_catch_clauses.kind, p_specific_catch_clauses);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clauses
		//

		public void TraverseCommon (specific_catch_clauses p_specific_catch_clauses)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_specific_catch_clauses.kind, p_specific_catch_clauses))
				p_specific_catch_clauses.Iterate (null, (node, appData) =>
				{
					specific_catch_clauses.production_kind kind = (specific_catch_clauses.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case specific_catch_clauses.production_kind.g_specific_catch_clauses_1:
							// traverse syntax tree node associated with production
							// specific-catch-clauses: specific-catch-clause

							TraverseCommon (node.m_specific_catch_clause);
							break;
						case specific_catch_clauses.production_kind.g_specific_catch_clauses_2:
							// traverse syntax tree node associated with production
							// specific-catch-clauses: specific-catch-clauses specific-catch-clause

							TraverseCommon (node.m_specific_catch_clause);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_specific_catch_clauses.kind, p_specific_catch_clauses);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule specific-catch-clauses

		//
		// create syntax tree node associated with production
		// specific-catch-clauses: specific-catch-clause

		//

		public specific_catch_clauses specific_catch_clauses_1 (specific_catch_clause p_specific_catch_clause)
		{
			specific_catch_clauses p_specific_catch_clauses_ref = new specific_catch_clauses(p_specific_catch_clause);
			p_specific_catch_clause.parent = p_specific_catch_clauses_ref;
			Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, specific_catch_clauses.production_kind.g_specific_catch_clauses_1, p_specific_catch_clauses_ref);
			return p_specific_catch_clauses_ref;
		}

		//
		// create syntax tree node associated with production
		// specific-catch-clauses: specific-catch-clauses specific-catch-clause

		//

		public specific_catch_clauses specific_catch_clauses_2 (specific_catch_clauses p_specific_catch_clauses, specific_catch_clause p_specific_catch_clause)
		{
			specific_catch_clauses p_specific_catch_clauses_ref = new specific_catch_clauses(p_specific_catch_clauses, p_specific_catch_clause);
			p_specific_catch_clauses.parent = p_specific_catch_clauses_ref;
			p_specific_catch_clause.parent = p_specific_catch_clauses_ref;
			Raise_specific_catch_clauses_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, specific_catch_clauses.production_kind.g_specific_catch_clauses_2, p_specific_catch_clauses_ref);
			return p_specific_catch_clauses_ref;
		}
		#endregion
	};
}
