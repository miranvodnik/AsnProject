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
	// class associated with syntax rule extern-alias-directives
	//

	[DataContract]
	public class	extern_alias_directives : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule extern-alias-directives
		public enum production_kind : ushort	// enumerated production(s) of syntax rule extern-alias-directives
		{
			g_extern_alias_directives_1 = 1,	// extern-alias-directive

			g_extern_alias_directives_2 = 2,	// extern-alias-directives extern-alias-directive

		};
		#endregion
		#region production markers associated with the syntax rule extern-alias-directives

		// markers associated with production: extern-alias-directives -> extern-alias-directive

		public enum production_marker_1 : ushort
		{
			m_extern_alias_directive,
			final
		};

		// markers associated with production: extern-alias-directives -> extern-alias-directives extern-alias-directive

		public enum production_marker_2 : ushort
		{
			m_extern_alias_directives,
			m_extern_alias_directive,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule extern-alias-directives

		// Constructor declaration(s) associated with production(s) of syntax rule extern-alias-directives

		//
		// Constructor associated with the following production(s)
		// extern-alias-directives -> extern-alias-directive

		//

		public extern_alias_directives (extern_alias_directive p_extern_alias_directive) : base ((uint) ProductionID._extern_alias_directives_ID, (uint) production_kind.g_extern_alias_directives_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_extern_alias_directive = p_extern_alias_directive;
		}

		//
		// Constructor associated with the following production(s)
		// extern-alias-directives -> extern-alias-directives extern-alias-directive

		//

		public extern_alias_directives (extern_alias_directives p_extern_alias_directives, extern_alias_directive p_extern_alias_directive) : base ((uint) ProductionID._extern_alias_directives_ID, (uint) production_kind.g_extern_alias_directives_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_extern_alias_directives = p_extern_alias_directives;
			children[1] = m_extern_alias_directive = p_extern_alias_directive;
		}

		public extern_alias_directives () { }

		// Copy constructor

		public extern_alias_directives (extern_alias_directives p_extern_alias_directives) : base (p_extern_alias_directives.id, p_extern_alias_directives.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_extern_alias_directives.appInfo;
			switch ((production_kind) p_extern_alias_directives.kind)
			{
				case production_kind.g_extern_alias_directives_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_extern_alias_directive = (p_extern_alias_directives.m_extern_alias_directive != null) ? new extern_alias_directive (p_extern_alias_directives.m_extern_alias_directive) : null) != null) m_extern_alias_directive.parent = this;
					break;
				case production_kind.g_extern_alias_directives_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_extern_alias_directives = (p_extern_alias_directives.m_extern_alias_directives != null) ? new extern_alias_directives (p_extern_alias_directives.m_extern_alias_directives) : null) != null) m_extern_alias_directives.parent = this;
					if ((children [1] = m_extern_alias_directive = (p_extern_alias_directives.m_extern_alias_directive != null) ? new extern_alias_directive (p_extern_alias_directives.m_extern_alias_directive) : null) != null) m_extern_alias_directive.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "extern_alias_directives" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new extern_alias_directives (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_extern_alias_directive?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule extern-alias-directives

		// Content changing function(s) associated with production(s) of syntax rule extern-alias-directives

		//
		// Content changing function associated with following production(s)
		// extern-alias-directives -> extern-alias-directive

		//

		public void change(extern_alias_directive p_extern_alias_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_extern_alias_directives_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_extern_alias_directive = p_extern_alias_directive;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// extern-alias-directives -> extern-alias-directives extern-alias-directive

		//

		public void change(extern_alias_directives p_extern_alias_directives, extern_alias_directive p_extern_alias_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_extern_alias_directives_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_extern_alias_directives = p_extern_alias_directives;
			children [1] = m_extern_alias_directive = p_extern_alias_directive;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule extern-alias-directives
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_extern_alias_directive != null) && node.m_extern_alias_directive.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule extern-alias-directives

		//
		// emit production tree node associated with any production of syntax rule extern-alias-directives
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_extern_alias_directives_1:
						// emit syntax tree node associated with production
						// extern-alias-directives: extern-alias-directive

						s += " " + node.m_extern_alias_directive.Emit (depth - 1);
						break;
					case production_kind.g_extern_alias_directives_2:
						// emit syntax tree node associated with production
						// extern-alias-directives: extern-alias-directives extern-alias-directive

						s += " " + node.m_extern_alias_directive.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule extern-alias-directives
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "extern_alias_directives (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_extern_alias_directives_1:
						// emit syntax tree node associated with production
						// extern-alias-directives: extern-alias-directive

						str += node.m_extern_alias_directive.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_extern_alias_directives_2:
						// emit syntax tree node associated with production
						// extern-alias-directives: extern-alias-directives extern-alias-directive

						str += ' ';
						str += node.m_extern_alias_directive.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule extern-alias-directives

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directives with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					extern_alias_directives.production_kind kind = (extern_alias_directives.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case extern_alias_directives.production_kind.g_extern_alias_directives_1:
							// traverse syntax tree node associated with production
							// extern-alias-directives: extern-alias-directive

							node.m_extern_alias_directive.Visit (visitor, appData);
							break;
						case extern_alias_directives.production_kind.g_extern_alias_directives_2:
							// traverse syntax tree node associated with production
							// extern-alias-directives: extern-alias-directives extern-alias-directive

							node.m_extern_alias_directive.Visit (visitor, appData);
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
			for (extern_alias_directives node = this; node != null; node = node.m_extern_alias_directives)
			{
				node.parent = parent;
				node.m_extern_alias_directive?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule extern-alias-directives
		//

		public void _init ()
		{
			m_extern_alias_directive = null;
			m_extern_alias_directives = null;
		}

		public delegate object IteratorDelegate (extern_alias_directives p_extern_alias_directives, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<extern_alias_directives> stack = new Stack<extern_alias_directives> ();
			extern_alias_directives p_extern_alias_directives;
			for (p_extern_alias_directives = this; p_extern_alias_directives != null; p_extern_alias_directives = p_extern_alias_directives.m_extern_alias_directives)
				stack.Push (p_extern_alias_directives);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule extern-alias-directives

		// counter of all nodes associated with syntax rule extern-alias-directives
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule extern-alias-directives
		[DataMember (Name = "m_extern_alias_directive")] public extern_alias_directive m_extern_alias_directive { get; private set; }
		[DataMember (Name = "m_extern_alias_directives")] public extern_alias_directives m_extern_alias_directives { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule extern-alias-directives

		// delegate function (callback) prototype associated with syntax rule extern-alias-directives
		public delegate bool extern_alias_directives_Callback (SyntaxTreeCallbackReason reason, extern_alias_directives.production_kind kind, extern_alias_directives p_extern_alias_directives);

		// event associated with syntax rule extern-alias-directives
		public event extern_alias_directives_Callback extern_alias_directives_Event;

		// event trigger associated with syntax rule extern-alias-directives
		public bool Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason reason, extern_alias_directives.production_kind kind, extern_alias_directives p_extern_alias_directives)
		{
			bool? status = extern_alias_directives_Event?.Invoke (reason, kind, p_extern_alias_directives);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule extern-alias-directives
		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directives
		//

		public void Traverse (extern_alias_directives p_extern_alias_directives)
		{
			if (p_extern_alias_directives.isLocked())
				return;
			if (Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (extern_alias_directives.production_kind) p_extern_alias_directives.kind, p_extern_alias_directives))
				p_extern_alias_directives.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					extern_alias_directives.production_kind kind = (extern_alias_directives.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case extern_alias_directives.production_kind.g_extern_alias_directives_1:
								// traverse syntax tree node associated with production
								// extern-alias-directives: extern-alias-directive

								if (Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_extern_alias_directive);
								node.turn_inc ();
								Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case extern_alias_directives.production_kind.g_extern_alias_directives_2:
								// traverse syntax tree node associated with production
								// extern-alias-directives: extern-alias-directives extern-alias-directive

								if (Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_extern_alias_directive);
								node.turn_inc ();
								Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (extern_alias_directives.production_kind) p_extern_alias_directives.kind, p_extern_alias_directives);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directives
		//

		public void TraverseCommon (extern_alias_directives p_extern_alias_directives)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_extern_alias_directives.kind, p_extern_alias_directives))
				p_extern_alias_directives.Iterate (null, (node, appData) =>
				{
					extern_alias_directives.production_kind kind = (extern_alias_directives.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case extern_alias_directives.production_kind.g_extern_alias_directives_1:
							// traverse syntax tree node associated with production
							// extern-alias-directives: extern-alias-directive

							TraverseCommon (node.m_extern_alias_directive);
							break;
						case extern_alias_directives.production_kind.g_extern_alias_directives_2:
							// traverse syntax tree node associated with production
							// extern-alias-directives: extern-alias-directives extern-alias-directive

							TraverseCommon (node.m_extern_alias_directive);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_extern_alias_directives.kind, p_extern_alias_directives);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule extern-alias-directives

		//
		// create syntax tree node associated with production
		// extern-alias-directives: extern-alias-directive

		//

		public extern_alias_directives extern_alias_directives_1 (extern_alias_directive p_extern_alias_directive)
		{
			extern_alias_directives p_extern_alias_directives_ref = new extern_alias_directives(p_extern_alias_directive);
			p_extern_alias_directive.parent = p_extern_alias_directives_ref;
			Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, extern_alias_directives.production_kind.g_extern_alias_directives_1, p_extern_alias_directives_ref);
			return p_extern_alias_directives_ref;
		}

		//
		// create syntax tree node associated with production
		// extern-alias-directives: extern-alias-directives extern-alias-directive

		//

		public extern_alias_directives extern_alias_directives_2 (extern_alias_directives p_extern_alias_directives, extern_alias_directive p_extern_alias_directive)
		{
			extern_alias_directives p_extern_alias_directives_ref = new extern_alias_directives(p_extern_alias_directives, p_extern_alias_directive);
			p_extern_alias_directives.parent = p_extern_alias_directives_ref;
			p_extern_alias_directive.parent = p_extern_alias_directives_ref;
			Raise_extern_alias_directives_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, extern_alias_directives.production_kind.g_extern_alias_directives_2, p_extern_alias_directives_ref);
			return p_extern_alias_directives_ref;
		}
		#endregion
	};
}
