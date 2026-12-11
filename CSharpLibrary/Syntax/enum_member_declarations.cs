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
	// class associated with syntax rule enum-member-declarations
	//

	[DataContract]
	public class	enum_member_declarations : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule enum-member-declarations
		public enum production_kind : ushort	// enumerated production(s) of syntax rule enum-member-declarations
		{
			g_enum_member_declarations_1 = 1,	// enum-member-declaration

			g_enum_member_declarations_2 = 2,	// enum-member-declarations ',' enum-member-declaration Left

		};
		#endregion
		#region production markers associated with the syntax rule enum-member-declarations

		// markers associated with production: enum-member-declarations -> enum-member-declaration

		public enum production_marker_1 : ushort
		{
			m_enum_member_declaration,
			final
		};

		// markers associated with production: enum-member-declarations -> enum-member-declarations ',' enum-member-declaration Left

		public enum production_marker_2 : ushort
		{
			m_enum_member_declarations,
			m_enum_member_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule enum-member-declarations

		// Constructor declaration(s) associated with production(s) of syntax rule enum-member-declarations

		//
		// Constructor associated with the following production(s)
		// enum-member-declarations -> enum-member-declaration

		//

		public enum_member_declarations (enum_member_declaration p_enum_member_declaration) : base ((uint) ProductionID._enum_member_declarations_ID, (uint) production_kind.g_enum_member_declarations_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_enum_member_declaration = p_enum_member_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// enum-member-declarations -> enum-member-declarations ',' enum-member-declaration Left

		//

		public enum_member_declarations (enum_member_declarations p_enum_member_declarations, SyntaxTreeToken p_token, enum_member_declaration p_enum_member_declaration) : base ((uint) ProductionID._enum_member_declarations_ID, (uint) production_kind.g_enum_member_declarations_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_enum_member_declarations = p_enum_member_declarations;
			children[1] = m_comma = p_token;
			children[2] = m_enum_member_declaration = p_enum_member_declaration;
		}

		public enum_member_declarations () { }

		// Copy constructor

		public enum_member_declarations (enum_member_declarations p_enum_member_declarations) : base (p_enum_member_declarations.id, p_enum_member_declarations.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_enum_member_declarations.appInfo;
			switch ((production_kind) p_enum_member_declarations.kind)
			{
				case production_kind.g_enum_member_declarations_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_enum_member_declaration = (p_enum_member_declarations.m_enum_member_declaration != null) ? new enum_member_declaration (p_enum_member_declarations.m_enum_member_declaration) : null) != null) m_enum_member_declaration.parent = this;
					break;
				case production_kind.g_enum_member_declarations_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_enum_member_declarations = (p_enum_member_declarations.m_enum_member_declarations != null) ? new enum_member_declarations (p_enum_member_declarations.m_enum_member_declarations) : null) != null) m_enum_member_declarations.parent = this;
					if ((children [1] = m_comma = (p_enum_member_declarations.m_comma != null) ? new SyntaxTreeToken (p_enum_member_declarations.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_enum_member_declaration = (p_enum_member_declarations.m_enum_member_declaration != null) ? new enum_member_declaration (p_enum_member_declarations.m_enum_member_declaration) : null) != null) m_enum_member_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "enum_member_declarations" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new enum_member_declarations (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_enum_member_declaration?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule enum-member-declarations

		// Content changing function(s) associated with production(s) of syntax rule enum-member-declarations

		//
		// Content changing function associated with following production(s)
		// enum-member-declarations -> enum-member-declaration

		//

		public void change(enum_member_declaration p_enum_member_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_member_declarations_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_enum_member_declaration = p_enum_member_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// enum-member-declarations -> enum-member-declarations ',' enum-member-declaration Left

		//

		public void change(enum_member_declarations p_enum_member_declarations, SyntaxTreeToken p_token, enum_member_declaration p_enum_member_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_member_declarations_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_enum_member_declarations = p_enum_member_declarations;
			children [1] = m_comma = p_token;
			children [2] = m_enum_member_declaration = p_enum_member_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule enum-member-declarations
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_enum_member_declaration != null) && node.m_enum_member_declaration.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule enum-member-declarations

		//
		// emit production tree node associated with any production of syntax rule enum-member-declarations
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_enum_member_declarations_1:
						// emit syntax tree node associated with production
						// enum-member-declarations: enum-member-declaration

						s += " " + node.m_enum_member_declaration.Emit (depth - 1);
						break;
					case production_kind.g_enum_member_declarations_2:
						// emit syntax tree node associated with production
						// enum-member-declarations: enum-member-declarations ',' enum-member-declaration Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_enum_member_declaration.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule enum-member-declarations
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "enum_member_declarations (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_enum_member_declarations_1:
						// emit syntax tree node associated with production
						// enum-member-declarations: enum-member-declaration

						str += node.m_enum_member_declaration.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_enum_member_declarations_2:
						// emit syntax tree node associated with production
						// enum-member-declarations: enum-member-declarations ',' enum-member-declaration Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_enum_member_declaration.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule enum-member-declarations

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule enum-member-declarations with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					enum_member_declarations.production_kind kind = (enum_member_declarations.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case enum_member_declarations.production_kind.g_enum_member_declarations_1:
							// traverse syntax tree node associated with production
							// enum-member-declarations: enum-member-declaration

							node.m_enum_member_declaration.Visit (visitor, appData);
							break;
						case enum_member_declarations.production_kind.g_enum_member_declarations_2:
							// traverse syntax tree node associated with production
							// enum-member-declarations: enum-member-declarations ',' enum-member-declaration Left

							node.m_comma.Visit (visitor, appData);
							node.m_enum_member_declaration.Visit (visitor, appData);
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
			for (enum_member_declarations node = this; node != null; node = node.m_enum_member_declarations)
			{
				node.parent = parent;
				node.m_enum_member_declaration?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule enum-member-declarations
		//

		public void _init ()
		{
			m_enum_member_declaration = null;
			m_enum_member_declarations = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (enum_member_declarations p_enum_member_declarations, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<enum_member_declarations> stack = new Stack<enum_member_declarations> ();
			enum_member_declarations p_enum_member_declarations;
			for (p_enum_member_declarations = this; p_enum_member_declarations != null; p_enum_member_declarations = p_enum_member_declarations.m_enum_member_declarations)
				stack.Push (p_enum_member_declarations);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule enum-member-declarations

		// counter of all nodes associated with syntax rule enum-member-declarations
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule enum-member-declarations
		[DataMember (Name = "m_enum_member_declaration")] public enum_member_declaration m_enum_member_declaration { get; private set; }
		[DataMember (Name = "m_enum_member_declarations")] public enum_member_declarations m_enum_member_declarations { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule enum-member-declarations

		// delegate function (callback) prototype associated with syntax rule enum-member-declarations
		public delegate bool enum_member_declarations_Callback (SyntaxTreeCallbackReason reason, enum_member_declarations.production_kind kind, enum_member_declarations p_enum_member_declarations);

		// event associated with syntax rule enum-member-declarations
		public event enum_member_declarations_Callback enum_member_declarations_Event;

		// event trigger associated with syntax rule enum-member-declarations
		public bool Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason reason, enum_member_declarations.production_kind kind, enum_member_declarations p_enum_member_declarations)
		{
			bool? status = enum_member_declarations_Event?.Invoke (reason, kind, p_enum_member_declarations);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule enum-member-declarations
		//
		// traverse syntax tree node associated with any production of syntax rule enum-member-declarations
		//

		public void Traverse (enum_member_declarations p_enum_member_declarations)
		{
			if (p_enum_member_declarations.isLocked())
				return;
			if (Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (enum_member_declarations.production_kind) p_enum_member_declarations.kind, p_enum_member_declarations))
				p_enum_member_declarations.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					enum_member_declarations.production_kind kind = (enum_member_declarations.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case enum_member_declarations.production_kind.g_enum_member_declarations_1:
								// traverse syntax tree node associated with production
								// enum-member-declarations: enum-member-declaration

								if (Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_enum_member_declaration);
								node.turn_inc ();
								Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case enum_member_declarations.production_kind.g_enum_member_declarations_2:
								// traverse syntax tree node associated with production
								// enum-member-declarations: enum-member-declarations ',' enum-member-declaration Left

								if (Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_enum_member_declaration);
								node.turn_inc ();
								Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (enum_member_declarations.production_kind) p_enum_member_declarations.kind, p_enum_member_declarations);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule enum-member-declarations
		//

		public void TraverseCommon (enum_member_declarations p_enum_member_declarations)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_enum_member_declarations.kind, p_enum_member_declarations))
				p_enum_member_declarations.Iterate (null, (node, appData) =>
				{
					enum_member_declarations.production_kind kind = (enum_member_declarations.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case enum_member_declarations.production_kind.g_enum_member_declarations_1:
							// traverse syntax tree node associated with production
							// enum-member-declarations: enum-member-declaration

							TraverseCommon (node.m_enum_member_declaration);
							break;
						case enum_member_declarations.production_kind.g_enum_member_declarations_2:
							// traverse syntax tree node associated with production
							// enum-member-declarations: enum-member-declarations ',' enum-member-declaration Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_enum_member_declaration);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_enum_member_declarations.kind, p_enum_member_declarations);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule enum-member-declarations

		//
		// create syntax tree node associated with production
		// enum-member-declarations: enum-member-declaration

		//

		public enum_member_declarations enum_member_declarations_1 (enum_member_declaration p_enum_member_declaration)
		{
			enum_member_declarations p_enum_member_declarations_ref = new enum_member_declarations(p_enum_member_declaration);
			p_enum_member_declaration.parent = p_enum_member_declarations_ref;
			Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_member_declarations.production_kind.g_enum_member_declarations_1, p_enum_member_declarations_ref);
			return p_enum_member_declarations_ref;
		}

		//
		// create syntax tree node associated with production
		// enum-member-declarations: enum-member-declarations ',' enum-member-declaration Left

		//

		public enum_member_declarations enum_member_declarations_2 (enum_member_declarations p_enum_member_declarations, SyntaxTreeToken p_token, enum_member_declaration p_enum_member_declaration)
		{
			enum_member_declarations p_enum_member_declarations_ref = new enum_member_declarations(p_enum_member_declarations, p_token, p_enum_member_declaration);
			p_enum_member_declarations.parent = p_enum_member_declarations_ref;
			p_token.parent = p_enum_member_declarations_ref;
			p_enum_member_declaration.parent = p_enum_member_declarations_ref;
			Raise_enum_member_declarations_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_member_declarations.production_kind.g_enum_member_declarations_2, p_enum_member_declarations_ref);
			return p_enum_member_declarations_ref;
		}
		#endregion
	};
}
