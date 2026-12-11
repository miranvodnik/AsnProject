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
	// class associated with syntax rule using-directives
	//

	[DataContract]
	public class	using_directives : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule using-directives
		public enum production_kind : ushort	// enumerated production(s) of syntax rule using-directives
		{
			g_using_directives_1 = 1,	// using-directive

			g_using_directives_2 = 2,	// using-directives using-directive

		};
		#endregion
		#region production markers associated with the syntax rule using-directives

		// markers associated with production: using-directives -> using-directive

		public enum production_marker_1 : ushort
		{
			m_using_directive,
			final
		};

		// markers associated with production: using-directives -> using-directives using-directive

		public enum production_marker_2 : ushort
		{
			m_using_directives,
			m_using_directive,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule using-directives

		// Constructor declaration(s) associated with production(s) of syntax rule using-directives

		//
		// Constructor associated with the following production(s)
		// using-directives -> using-directive

		//

		public using_directives (using_directive p_using_directive) : base ((uint) ProductionID._using_directives_ID, (uint) production_kind.g_using_directives_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_using_directive = p_using_directive;
		}

		//
		// Constructor associated with the following production(s)
		// using-directives -> using-directives using-directive

		//

		public using_directives (using_directives p_using_directives, using_directive p_using_directive) : base ((uint) ProductionID._using_directives_ID, (uint) production_kind.g_using_directives_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_using_directives = p_using_directives;
			children[1] = m_using_directive = p_using_directive;
		}

		public using_directives () { }

		// Copy constructor

		public using_directives (using_directives p_using_directives) : base (p_using_directives.id, p_using_directives.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_using_directives.appInfo;
			switch ((production_kind) p_using_directives.kind)
			{
				case production_kind.g_using_directives_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_using_directive = (p_using_directives.m_using_directive != null) ? new using_directive (p_using_directives.m_using_directive) : null) != null) m_using_directive.parent = this;
					break;
				case production_kind.g_using_directives_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_using_directives = (p_using_directives.m_using_directives != null) ? new using_directives (p_using_directives.m_using_directives) : null) != null) m_using_directives.parent = this;
					if ((children [1] = m_using_directive = (p_using_directives.m_using_directive != null) ? new using_directive (p_using_directives.m_using_directive) : null) != null) m_using_directive.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "using_directives" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new using_directives (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_using_directive?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule using-directives

		// Content changing function(s) associated with production(s) of syntax rule using-directives

		//
		// Content changing function associated with following production(s)
		// using-directives -> using-directive

		//

		public void change(using_directive p_using_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_using_directives_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_using_directive = p_using_directive;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// using-directives -> using-directives using-directive

		//

		public void change(using_directives p_using_directives, using_directive p_using_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_using_directives_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_using_directives = p_using_directives;
			children [1] = m_using_directive = p_using_directive;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule using-directives
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_using_directive != null) && node.m_using_directive.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule using-directives

		//
		// emit production tree node associated with any production of syntax rule using-directives
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_using_directives_1:
						// emit syntax tree node associated with production
						// using-directives: using-directive

						s += " " + node.m_using_directive.Emit (depth - 1);
						break;
					case production_kind.g_using_directives_2:
						// emit syntax tree node associated with production
						// using-directives: using-directives using-directive

						s += " " + node.m_using_directive.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule using-directives
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "using_directives (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_using_directives_1:
						// emit syntax tree node associated with production
						// using-directives: using-directive

						str += node.m_using_directive.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_using_directives_2:
						// emit syntax tree node associated with production
						// using-directives: using-directives using-directive

						str += ' ';
						str += node.m_using_directive.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule using-directives

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule using-directives with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					using_directives.production_kind kind = (using_directives.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case using_directives.production_kind.g_using_directives_1:
							// traverse syntax tree node associated with production
							// using-directives: using-directive

							node.m_using_directive.Visit (visitor, appData);
							break;
						case using_directives.production_kind.g_using_directives_2:
							// traverse syntax tree node associated with production
							// using-directives: using-directives using-directive

							node.m_using_directive.Visit (visitor, appData);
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
			for (using_directives node = this; node != null; node = node.m_using_directives)
			{
				node.parent = parent;
				node.m_using_directive?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule using-directives
		//

		public void _init ()
		{
			m_using_directive = null;
			m_using_directives = null;
		}

		public delegate object IteratorDelegate (using_directives p_using_directives, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<using_directives> stack = new Stack<using_directives> ();
			using_directives p_using_directives;
			for (p_using_directives = this; p_using_directives != null; p_using_directives = p_using_directives.m_using_directives)
				stack.Push (p_using_directives);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule using-directives

		// counter of all nodes associated with syntax rule using-directives
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule using-directives
		[DataMember (Name = "m_using_directive")] public using_directive m_using_directive { get; private set; }
		[DataMember (Name = "m_using_directives")] public using_directives m_using_directives { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule using-directives

		// delegate function (callback) prototype associated with syntax rule using-directives
		public delegate bool using_directives_Callback (SyntaxTreeCallbackReason reason, using_directives.production_kind kind, using_directives p_using_directives);

		// event associated with syntax rule using-directives
		public event using_directives_Callback using_directives_Event;

		// event trigger associated with syntax rule using-directives
		public bool Raise_using_directives_Event (SyntaxTreeCallbackReason reason, using_directives.production_kind kind, using_directives p_using_directives)
		{
			bool? status = using_directives_Event?.Invoke (reason, kind, p_using_directives);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule using-directives
		//
		// traverse syntax tree node associated with any production of syntax rule using-directives
		//

		public void Traverse (using_directives p_using_directives)
		{
			if (p_using_directives.isLocked())
				return;
			if (Raise_using_directives_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (using_directives.production_kind) p_using_directives.kind, p_using_directives))
				p_using_directives.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					using_directives.production_kind kind = (using_directives.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_using_directives_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case using_directives.production_kind.g_using_directives_1:
								// traverse syntax tree node associated with production
								// using-directives: using-directive

								if (Raise_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_using_directive);
								node.turn_inc ();
								Raise_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case using_directives.production_kind.g_using_directives_2:
								// traverse syntax tree node associated with production
								// using-directives: using-directives using-directive

								if (Raise_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_using_directive);
								node.turn_inc ();
								Raise_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_using_directives_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_using_directives_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (using_directives.production_kind) p_using_directives.kind, p_using_directives);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule using-directives
		//

		public void TraverseCommon (using_directives p_using_directives)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_using_directives.kind, p_using_directives))
				p_using_directives.Iterate (null, (node, appData) =>
				{
					using_directives.production_kind kind = (using_directives.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case using_directives.production_kind.g_using_directives_1:
							// traverse syntax tree node associated with production
							// using-directives: using-directive

							TraverseCommon (node.m_using_directive);
							break;
						case using_directives.production_kind.g_using_directives_2:
							// traverse syntax tree node associated with production
							// using-directives: using-directives using-directive

							TraverseCommon (node.m_using_directive);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_using_directives.kind, p_using_directives);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule using-directives

		//
		// create syntax tree node associated with production
		// using-directives: using-directive

		//

		public using_directives using_directives_1 (using_directive p_using_directive)
		{
			using_directives p_using_directives_ref = new using_directives(p_using_directive);
			p_using_directive.parent = p_using_directives_ref;
			Raise_using_directives_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, using_directives.production_kind.g_using_directives_1, p_using_directives_ref);
			return p_using_directives_ref;
		}

		//
		// create syntax tree node associated with production
		// using-directives: using-directives using-directive

		//

		public using_directives using_directives_2 (using_directives p_using_directives, using_directive p_using_directive)
		{
			using_directives p_using_directives_ref = new using_directives(p_using_directives, p_using_directive);
			p_using_directives.parent = p_using_directives_ref;
			p_using_directive.parent = p_using_directives_ref;
			Raise_using_directives_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, using_directives.production_kind.g_using_directives_2, p_using_directives_ref);
			return p_using_directives_ref;
		}
		#endregion
	};
}
