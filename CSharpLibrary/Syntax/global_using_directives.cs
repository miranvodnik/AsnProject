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
	// class associated with syntax rule global-using-directives
	//

	[DataContract]
	public class	global_using_directives : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule global-using-directives
		public enum production_kind : ushort	// enumerated production(s) of syntax rule global-using-directives
		{
			g_global_using_directives_1 = 1,	// global-using-directive

			g_global_using_directives_2 = 2,	// global-using-directives global-using-directive

		};
		#endregion
		#region production markers associated with the syntax rule global-using-directives

		// markers associated with production: global-using-directives -> global-using-directive

		public enum production_marker_1 : ushort
		{
			m_global_using_directive,
			final
		};

		// markers associated with production: global-using-directives -> global-using-directives global-using-directive

		public enum production_marker_2 : ushort
		{
			m_global_using_directives,
			m_global_using_directive,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule global-using-directives

		// Constructor declaration(s) associated with production(s) of syntax rule global-using-directives

		//
		// Constructor associated with the following production(s)
		// global-using-directives -> global-using-directive

		//

		public global_using_directives (global_using_directive p_global_using_directive) : base ((uint) ProductionID._global_using_directives_ID, (uint) production_kind.g_global_using_directives_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_global_using_directive = p_global_using_directive;
		}

		//
		// Constructor associated with the following production(s)
		// global-using-directives -> global-using-directives global-using-directive

		//

		public global_using_directives (global_using_directives p_global_using_directives, global_using_directive p_global_using_directive) : base ((uint) ProductionID._global_using_directives_ID, (uint) production_kind.g_global_using_directives_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_global_using_directives = p_global_using_directives;
			children[1] = m_global_using_directive = p_global_using_directive;
		}

		public global_using_directives () { }

		// Copy constructor

		public global_using_directives (global_using_directives p_global_using_directives) : base (p_global_using_directives.id, p_global_using_directives.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_global_using_directives.appInfo;
			switch ((production_kind) p_global_using_directives.kind)
			{
				case production_kind.g_global_using_directives_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_global_using_directive = (p_global_using_directives.m_global_using_directive != null) ? new global_using_directive (p_global_using_directives.m_global_using_directive) : null) != null) m_global_using_directive.parent = this;
					break;
				case production_kind.g_global_using_directives_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_global_using_directives = (p_global_using_directives.m_global_using_directives != null) ? new global_using_directives (p_global_using_directives.m_global_using_directives) : null) != null) m_global_using_directives.parent = this;
					if ((children [1] = m_global_using_directive = (p_global_using_directives.m_global_using_directive != null) ? new global_using_directive (p_global_using_directives.m_global_using_directive) : null) != null) m_global_using_directive.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "global_using_directives" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new global_using_directives (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_global_using_directive?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule global-using-directives

		// Content changing function(s) associated with production(s) of syntax rule global-using-directives

		//
		// Content changing function associated with following production(s)
		// global-using-directives -> global-using-directive

		//

		public void change(global_using_directive p_global_using_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_using_directives_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_global_using_directive = p_global_using_directive;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// global-using-directives -> global-using-directives global-using-directive

		//

		public void change(global_using_directives p_global_using_directives, global_using_directive p_global_using_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_using_directives_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_global_using_directives = p_global_using_directives;
			children [1] = m_global_using_directive = p_global_using_directive;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule global-using-directives
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_global_using_directive != null) && node.m_global_using_directive.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule global-using-directives

		//
		// emit production tree node associated with any production of syntax rule global-using-directives
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_global_using_directives_1:
						// emit syntax tree node associated with production
						// global-using-directives: global-using-directive

						s += " " + node.m_global_using_directive.Emit (depth - 1);
						break;
					case production_kind.g_global_using_directives_2:
						// emit syntax tree node associated with production
						// global-using-directives: global-using-directives global-using-directive

						s += " " + node.m_global_using_directive.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule global-using-directives
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "global_using_directives (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_global_using_directives_1:
						// emit syntax tree node associated with production
						// global-using-directives: global-using-directive

						str += node.m_global_using_directive.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_global_using_directives_2:
						// emit syntax tree node associated with production
						// global-using-directives: global-using-directives global-using-directive

						str += ' ';
						str += node.m_global_using_directive.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule global-using-directives

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule global-using-directives with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					global_using_directives.production_kind kind = (global_using_directives.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case global_using_directives.production_kind.g_global_using_directives_1:
							// traverse syntax tree node associated with production
							// global-using-directives: global-using-directive

							node.m_global_using_directive.Visit (visitor, appData);
							break;
						case global_using_directives.production_kind.g_global_using_directives_2:
							// traverse syntax tree node associated with production
							// global-using-directives: global-using-directives global-using-directive

							node.m_global_using_directive.Visit (visitor, appData);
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
			for (global_using_directives node = this; node != null; node = node.m_global_using_directives)
			{
				node.parent = parent;
				node.m_global_using_directive?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule global-using-directives
		//

		public void _init ()
		{
			m_global_using_directive = null;
			m_global_using_directives = null;
		}

		public delegate object IteratorDelegate (global_using_directives p_global_using_directives, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<global_using_directives> stack = new Stack<global_using_directives> ();
			global_using_directives p_global_using_directives;
			for (p_global_using_directives = this; p_global_using_directives != null; p_global_using_directives = p_global_using_directives.m_global_using_directives)
				stack.Push (p_global_using_directives);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule global-using-directives

		// counter of all nodes associated with syntax rule global-using-directives
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule global-using-directives
		[DataMember (Name = "m_global_using_directive")] public global_using_directive m_global_using_directive { get; private set; }
		[DataMember (Name = "m_global_using_directives")] public global_using_directives m_global_using_directives { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule global-using-directives

		// delegate function (callback) prototype associated with syntax rule global-using-directives
		public delegate bool global_using_directives_Callback (SyntaxTreeCallbackReason reason, global_using_directives.production_kind kind, global_using_directives p_global_using_directives);

		// event associated with syntax rule global-using-directives
		public event global_using_directives_Callback global_using_directives_Event;

		// event trigger associated with syntax rule global-using-directives
		public bool Raise_global_using_directives_Event (SyntaxTreeCallbackReason reason, global_using_directives.production_kind kind, global_using_directives p_global_using_directives)
		{
			bool? status = global_using_directives_Event?.Invoke (reason, kind, p_global_using_directives);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule global-using-directives
		//
		// traverse syntax tree node associated with any production of syntax rule global-using-directives
		//

		public void Traverse (global_using_directives p_global_using_directives)
		{
			if (p_global_using_directives.isLocked())
				return;
			if (Raise_global_using_directives_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (global_using_directives.production_kind) p_global_using_directives.kind, p_global_using_directives))
				p_global_using_directives.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					global_using_directives.production_kind kind = (global_using_directives.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_global_using_directives_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case global_using_directives.production_kind.g_global_using_directives_1:
								// traverse syntax tree node associated with production
								// global-using-directives: global-using-directive

								if (Raise_global_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_global_using_directive);
								node.turn_inc ();
								Raise_global_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case global_using_directives.production_kind.g_global_using_directives_2:
								// traverse syntax tree node associated with production
								// global-using-directives: global-using-directives global-using-directive

								if (Raise_global_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_global_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_global_using_directive);
								node.turn_inc ();
								Raise_global_using_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_global_using_directives_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_global_using_directives_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (global_using_directives.production_kind) p_global_using_directives.kind, p_global_using_directives);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule global-using-directives
		//

		public void TraverseCommon (global_using_directives p_global_using_directives)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_global_using_directives.kind, p_global_using_directives))
				p_global_using_directives.Iterate (null, (node, appData) =>
				{
					global_using_directives.production_kind kind = (global_using_directives.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case global_using_directives.production_kind.g_global_using_directives_1:
							// traverse syntax tree node associated with production
							// global-using-directives: global-using-directive

							TraverseCommon (node.m_global_using_directive);
							break;
						case global_using_directives.production_kind.g_global_using_directives_2:
							// traverse syntax tree node associated with production
							// global-using-directives: global-using-directives global-using-directive

							TraverseCommon (node.m_global_using_directive);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_global_using_directives.kind, p_global_using_directives);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule global-using-directives

		//
		// create syntax tree node associated with production
		// global-using-directives: global-using-directive

		//

		public global_using_directives global_using_directives_1 (global_using_directive p_global_using_directive)
		{
			global_using_directives p_global_using_directives_ref = new global_using_directives(p_global_using_directive);
			p_global_using_directive.parent = p_global_using_directives_ref;
			Raise_global_using_directives_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_using_directives.production_kind.g_global_using_directives_1, p_global_using_directives_ref);
			return p_global_using_directives_ref;
		}

		//
		// create syntax tree node associated with production
		// global-using-directives: global-using-directives global-using-directive

		//

		public global_using_directives global_using_directives_2 (global_using_directives p_global_using_directives, global_using_directive p_global_using_directive)
		{
			global_using_directives p_global_using_directives_ref = new global_using_directives(p_global_using_directives, p_global_using_directive);
			p_global_using_directives.parent = p_global_using_directives_ref;
			p_global_using_directive.parent = p_global_using_directives_ref;
			Raise_global_using_directives_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_using_directives.production_kind.g_global_using_directives_2, p_global_using_directives_ref);
			return p_global_using_directives_ref;
		}
		#endregion
	};
}
