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
	// class associated with syntax rule commas
	//

	[DataContract]
	public class	commas : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule commas
		public enum production_kind : ushort	// enumerated production(s) of syntax rule commas
		{
			g_commas_1 = 1,	// ','

			g_commas_2 = 2,	// commas ','

		};
		#endregion
		#region production markers associated with the syntax rule commas

		// markers associated with production: commas -> ','

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: commas -> commas ','

		public enum production_marker_2 : ushort
		{
			m_commas,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule commas

		// Constructor declaration(s) associated with production(s) of syntax rule commas

		//
		// Constructor associated with the following production(s)
		// commas -> ','

		//

		public commas (SyntaxTreeToken p_token) : base ((uint) ProductionID._commas_ID, (uint) production_kind.g_commas_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_comma = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// commas -> commas ','

		//

		public commas (commas p_commas, SyntaxTreeToken p_token) : base ((uint) ProductionID._commas_ID, (uint) production_kind.g_commas_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_commas = p_commas;
			children[1] = m_comma = p_token;
		}

		public commas () { }

		// Copy constructor

		public commas (commas p_commas) : base (p_commas.id, p_commas.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_commas.appInfo;
			switch ((production_kind) p_commas.kind)
			{
				case production_kind.g_commas_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_comma = (p_commas.m_comma != null) ? new SyntaxTreeToken (p_commas.m_comma) : null) != null) m_comma.parent = this;
					break;
				case production_kind.g_commas_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_commas = (p_commas.m_commas != null) ? new commas (p_commas.m_commas) : null) != null) m_commas.parent = this;
					if ((children [1] = m_comma = (p_commas.m_comma != null) ? new SyntaxTreeToken (p_commas.m_comma) : null) != null) m_comma.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "commas" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new commas (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule commas

		// Content changing function(s) associated with production(s) of syntax rule commas

		//
		// Content changing function associated with following production(s)
		// commas -> ','

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_commas_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_comma = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// commas -> commas ','

		//

		public void change(commas p_commas, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_commas_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_commas = p_commas;
			children [1] = m_comma = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule commas
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule commas

		//
		// emit production tree node associated with any production of syntax rule commas
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_commas_1:
						// emit syntax tree node associated with production
						// commas: ','

						s += " " + node.m_comma.Emit (depth - 1);
						break;
					case production_kind.g_commas_2:
						// emit syntax tree node associated with production
						// commas: commas ','

						s += " " + node.m_comma.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule commas
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "commas (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_commas_1:
						// emit syntax tree node associated with production
						// commas: ','

						str += "comma";
						break;
					case production_kind.g_commas_2:
						// emit syntax tree node associated with production
						// commas: commas ','

						str += ' ';
						str += "comma";
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule commas

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule commas with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					commas.production_kind kind = (commas.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case commas.production_kind.g_commas_1:
							// traverse syntax tree node associated with production
							// commas: ','

							node.m_comma.Visit (visitor, appData);
							break;
						case commas.production_kind.g_commas_2:
							// traverse syntax tree node associated with production
							// commas: commas ','

							node.m_comma.Visit (visitor, appData);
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
			for (commas node = this; node != null; node = node.m_commas)
			{
				node.parent = parent;
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule commas
		//

		public void _init ()
		{
			m_comma = null;
			m_commas = null;
		}

		public delegate object IteratorDelegate (commas p_commas, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<commas> stack = new Stack<commas> ();
			commas p_commas;
			for (p_commas = this; p_commas != null; p_commas = p_commas.m_commas)
				stack.Push (p_commas);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule commas

		// counter of all nodes associated with syntax rule commas
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule commas
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		[DataMember (Name = "m_commas")] public commas m_commas { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule commas

		// delegate function (callback) prototype associated with syntax rule commas
		public delegate bool commas_Callback (SyntaxTreeCallbackReason reason, commas.production_kind kind, commas p_commas);

		// event associated with syntax rule commas
		public event commas_Callback commas_Event;

		// event trigger associated with syntax rule commas
		public bool Raise_commas_Event (SyntaxTreeCallbackReason reason, commas.production_kind kind, commas p_commas)
		{
			bool? status = commas_Event?.Invoke (reason, kind, p_commas);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule commas
		//
		// traverse syntax tree node associated with any production of syntax rule commas
		//

		public void Traverse (commas p_commas)
		{
			if (p_commas.isLocked())
				return;
			if (Raise_commas_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (commas.production_kind) p_commas.kind, p_commas))
				p_commas.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					commas.production_kind kind = (commas.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_commas_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case commas.production_kind.g_commas_1:
								// traverse syntax tree node associated with production
								// commas: ','

							break;
							case commas.production_kind.g_commas_2:
								// traverse syntax tree node associated with production
								// commas: commas ','

								if (Raise_commas_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								Raise_commas_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_commas_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_commas_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (commas.production_kind) p_commas.kind, p_commas);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule commas
		//

		public void TraverseCommon (commas p_commas)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_commas.kind, p_commas))
				p_commas.Iterate (null, (node, appData) =>
				{
					commas.production_kind kind = (commas.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case commas.production_kind.g_commas_1:
							// traverse syntax tree node associated with production
							// commas: ','

							TraverseCommon (node.m_comma);
							break;
						case commas.production_kind.g_commas_2:
							// traverse syntax tree node associated with production
							// commas: commas ','

							TraverseCommon (node.m_comma);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_commas.kind, p_commas);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule commas

		//
		// create syntax tree node associated with production
		// commas: ','

		//

		public commas commas_1 (SyntaxTreeToken p_token)
		{
			commas p_commas_ref = new commas(p_token);
			p_token.parent = p_commas_ref;
			Raise_commas_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, commas.production_kind.g_commas_1, p_commas_ref);
			return p_commas_ref;
		}

		//
		// create syntax tree node associated with production
		// commas: commas ','

		//

		public commas commas_2 (commas p_commas, SyntaxTreeToken p_token)
		{
			commas p_commas_ref = new commas(p_commas, p_token);
			p_commas.parent = p_commas_ref;
			p_token.parent = p_commas_ref;
			Raise_commas_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, commas.production_kind.g_commas_2, p_commas_ref);
			return p_commas_ref;
		}
		#endregion
	};
}
